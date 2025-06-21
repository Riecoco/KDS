using Microsoft.Data.SqlClient;
using Chapeau.Models;

namespace Chapeau.Repositories.Payment_and_Bill_Repo
{
    //remove try catch ,  keep it just in controller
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
            // This method is now unused, but must exist.
            throw new NotImplementedException("Use PaymentService.FinishPayment instead.");
        }
        public int InsertBill(PaymentInfo payment, SqlConnection conn, SqlTransaction transaction)
        {
            try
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
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in InsertBill: {ex.Message}");
                throw; // Rethrow to allow rollback in calling method
            }
        }

        public int InsertBillMultiplePayments(List<PaymentInfo> payments, SqlConnection conn, SqlTransaction transaction)
        {
            try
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
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in InsertBillMultiplePayments: {ex.Message}");
                throw; // Let the calling method handle transaction rollback
            }
        }


        public void InsertPayment(PaymentInfo payment, int billId, SqlConnection conn, SqlTransaction transaction)
        {
            try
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
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in InsertPayment (BillID {billId}): {ex.Message}");
                throw; // Let caller handle rollback
            }
        }

        public void MarkOrderCompleted(PaymentInfo payment, SqlConnection conn, SqlTransaction transaction)
        {
            try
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
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in MarkOrderCompleted (OrderID {payment.OrderID}): {ex.Message}");
                throw; // Allow transaction rollback by caller
            }
        }

        public void FreeTable(PaymentInfo payment, SqlConnection conn, SqlTransaction transaction)
        {
            try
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
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in FreeTable (TableID {payment.TableID}): {ex.Message}");
                throw; // Rethrow to allow transaction rollback
            }
        }
    }
}
