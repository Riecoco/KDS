using Microsoft.Data.SqlClient;
using Chapeau.Models;

namespace Chapeau.Repositories.Payment_and_Bill_Repo
{
    // Removed try-catch blocks; error handling should be in the controller
    public class DbPaymentRepository : IPaymentRepository
    {

        private readonly string _connectionString;

        public DbPaymentRepository(IConfiguration configuration)
        {
            //get (database) connectionstring from appsettings
            _connectionString = configuration.GetConnectionString("g3project");
        }

        public bool FinishPayment(PaymentInfo payment)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        int billId = InsertBill(payment, conn, transaction);
                        InsertPayment(payment, billId, conn, transaction);
                        MarkOrderCompleted(payment, conn, transaction);
                        FreeTable(payment, conn, transaction);

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine("❌ DB Error: " + ex.Message);
                        return false;
                    }
                }
            }
            // This method is now unused, but must exist.
            // throw new NotImplementedException("Use PaymentService.FinishPayment instead.");
        }
        public bool FinishSplitPayments(List<PaymentInfo> payments)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        int billId = InsertBillMultiplePayments(payments, conn, transaction);

                        foreach (var payment in payments)
                        {
                            InsertPayment(payment, billId, conn, transaction);
                        }

                        // Mark order completed and free the table using first payment
                        InsertPayment(payments[0], billId, conn, transaction);
                        MarkOrderCompleted(payments[0], conn, transaction);
                        FreeTable(payments[0], conn, transaction);

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine("❌ DB Error: " + ex.Message);
                        return false;
                    }
                }
            }
        }


        public int InsertBill(PaymentInfo payment, SqlConnection conn, SqlTransaction transaction)
        {
            using (SqlCommand cmd = new SqlCommand(@"
                INSERT INTO BILL (DateTime, TotalAmount, VatAmount, TipAmount, OrderID)
                VALUES (@DateTime, @TotalAmount, @VatAmount, @TipAmount, @OrderID);
                SELECT SCOPE_IDENTITY();", conn, transaction))
            {
                cmd.Parameters.AddWithValue("@DateTime", payment.PaymentDatetime);
                cmd.Parameters.AddWithValue("@TotalAmount", payment.TotalAmountToPay);
                cmd.Parameters.AddWithValue("@VatAmount", payment.VATLow + payment.VATHigh);
                cmd.Parameters.AddWithValue("@TipAmount", payment.TipAmount ?? 0);
                cmd.Parameters.AddWithValue("@OrderID", payment.OrderID);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public int InsertBillMultiplePayments(List<PaymentInfo> payments, SqlConnection conn, SqlTransaction transaction)
        {
            if (payments == null || payments.Count == 0)
                throw new ArgumentException("Payment list cannot be null or empty.");

            var first = payments.First();
            decimal totalAmount = payments.Sum(p => p.TotalAmountToPay);
            decimal totalTip = payments.Sum(p => p.TipAmount ?? 0);
            decimal vatTotal = payments.Sum(p => p.VATLow + p.VATHigh);

            using (SqlCommand cmd = new SqlCommand(@"
                INSERT INTO BILL (DateTime, TotalAmount, VatAmount, TipAmount, OrderID)
                VALUES (@DateTime, @TotalAmount, @VatAmount, @TipAmount, @OrderID);
                SELECT SCOPE_IDENTITY();", conn, transaction))
            {
                cmd.Parameters.AddWithValue("@DateTime", first.PaymentDatetime);
                cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                cmd.Parameters.AddWithValue("@VatAmount", vatTotal);
                cmd.Parameters.AddWithValue("@TipAmount", totalTip);
                cmd.Parameters.AddWithValue("@OrderID", first.OrderID);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void InsertPayment(PaymentInfo payment, int billId, SqlConnection conn, SqlTransaction transaction)
        {
            using (SqlCommand cmd = new SqlCommand(@"
                INSERT INTO PAYMENT (BillID, PaymentMethod, TipAmount, PaymentDatetime, PaymentStatus, Feedback)
                VALUES (@BillID, @PaymentMethod, @TipAmount, @PaymentDatetime, 'Completed', @Feedback);", conn, transaction))
            {
                cmd.Parameters.AddWithValue("@BillID", billId);
                cmd.Parameters.AddWithValue("@PaymentMethod", payment.PaymentMethod switch
                {
                    PaymentMethod.Cash => "Cash",
                    PaymentMethod.CreditCard => "Credit Card",
                    PaymentMethod.DebitCard => "Debit Card",
                    _ => throw new ArgumentOutOfRangeException(nameof(payment.PaymentMethod), "Invalid payment method")
                });
                cmd.Parameters.AddWithValue("@TipAmount", payment.TipAmount ?? 0);
                cmd.Parameters.AddWithValue("@PaymentDatetime", payment.PaymentDatetime);
                cmd.Parameters.AddWithValue("@Feedback", payment.Feedback ?? (object)DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public void MarkOrderCompleted(PaymentInfo payment, SqlConnection conn, SqlTransaction transaction)
        {
            using (SqlCommand cmd = new SqlCommand(@"
                UPDATE ORDERS
                SET IsCompleted = 1, Feedback = @Feedback
                WHERE OrderID = @OrderID;", conn, transaction))
            {
                cmd.Parameters.AddWithValue("@OrderID", payment.OrderID);
                cmd.Parameters.AddWithValue("@Feedback", payment.Feedback ?? (object)DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public void FreeTable(PaymentInfo payment, SqlConnection conn, SqlTransaction transaction)
        {
            using (SqlCommand cmd = new SqlCommand(@"
                UPDATE TABLES
                SET Status = 'Free'
                WHERE TableID = @TableID;", conn, transaction))
            {
                cmd.Parameters.AddWithValue("@TableID", payment.TableID);
                cmd.ExecuteNonQuery();
            }
        }
    }
}