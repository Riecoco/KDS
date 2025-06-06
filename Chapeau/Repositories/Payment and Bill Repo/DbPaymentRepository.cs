using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Chapeau.ViewModels;
using Chapeau.Models;

namespace Chapeau.Repositories.Payment_and_Bill_Repo
{
    public class DbPaymentRepository : IPaymentRepository
    {

        private readonly string _connectionString;
        private readonly IBillRepository _billRepository;

        public DbPaymentRepository(string connectionString, IBillRepository billRepository)
        {
            _connectionString = connectionString;
            _billRepository = billRepository;
        }
        public bool FinishPayment(PaymentInfo payment)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();


                    // Insert into BILL

                    // Insert into BILL and capture BillID

                    int billId;
                    using (SqlCommand cmd = new SqlCommand(@"
                INSERT INTO BILL (DateTime, TotalAmount, VatAmount, TipAmount, OrderID)
                VALUES (@DateTime, @TotalAmount, @VatAmount, @TipAmount, @OrderID);
                SELECT SCOPE_IDENTITY();", conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@DateTime", payment.PaymentDatetime);
                        cmd.Parameters.AddWithValue("@TotalAmount", payment.TotalAmount);
                        cmd.Parameters.AddWithValue("@VatAmount", payment.VATLow + payment.VATHigh);
                        cmd.Parameters.AddWithValue("@TipAmount", payment.TipAmount ?? 0);

                    try
                    {
                        int billId = InsertBill(payment, conn, transaction);
                        InsertPayment(payment, billId, conn, transaction);
                        MarkOrderCompleted(payment, conn, transaction);
                        FreeTable(payment, conn, transaction);


                        transaction.Commit();
                        return true;

                        cmd.Parameters.AddWithValue("@OrderID", payment.OrderID); // ✅ Add this!

                        billId = Convert.ToInt32(cmd.ExecuteScalar());

                    }


                    // Insert into PAYMENT table
                    using (SqlCommand cmd = new SqlCommand(@"
                INSERT INTO PAYMENT (BillID, PaymentMethod, TipAmount, PaymentDatetime, PaymentStatus)
                VALUES (@BillID, @PaymentMethod, @TipAmount, @PaymentDatetime, 'Completed');", conn, transaction))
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
                        cmd.ExecuteNonQuery();
                    }

                    // Mark the order as completed
                    using (SqlCommand cmd = new SqlCommand(@"
                UPDATE ORDERS
                SET IsCompleted = 1, Feedback = @Feedback
                WHERE OrderID = @OrderID;", conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@OrderID", payment.OrderID);
                        cmd.Parameters.AddWithValue("@Feedback", payment.Feedback ?? (object)DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }

                    // Free the table
                    using (SqlCommand cmd = new SqlCommand(@"
                UPDATE TABLES
                SET Status = 'Free'
                WHERE TableID = @TableID;", conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@TableID", payment.TableID);
                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine("❌ FinishPayment transaction error: " + ex.Message);
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ FinishPayment error: " + ex.Message);
                return false;
            }
        }

        private int InsertBill(PaymentInfo payment, SqlConnection conn, SqlTransaction transaction)
        {
            using (SqlCommand cmd = new SqlCommand(@"
                INSERT INTO BILL (DateTime, TotalAmount, VatAmount, TipAmount, OrderID)
                VALUES (@DateTime, @TotalAmount, @VatAmount, @TipAmount, @OrderID);
                SELECT SCOPE_IDENTITY();", conn, transaction))
            {
                cmd.Parameters.AddWithValue("@DateTime", payment.PaymentDatetime);
                cmd.Parameters.AddWithValue("@TotalAmount", payment.TotalAmount);
                cmd.Parameters.AddWithValue("@VatAmount", payment.VATLow + payment.VATHigh);
                cmd.Parameters.AddWithValue("@TipAmount", payment.TipAmount ?? 0);
                cmd.Parameters.AddWithValue("@OrderID", payment.OrderID);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private void InsertPayment(PaymentInfo payment, int billId, SqlConnection conn, SqlTransaction transaction)
        {
            using (SqlCommand cmd = new SqlCommand(@"
                INSERT INTO PAYMENT (BillID, PaymentMethod, TipAmount, PaymentDatetime, PaymentStatus)
                VALUES (@BillID, @PaymentMethod, @TipAmount, @PaymentDatetime, 'Completed');", conn, transaction))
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
                cmd.ExecuteNonQuery();
            }
        }

        private void MarkOrderCompleted(PaymentInfo payment, SqlConnection conn, SqlTransaction transaction)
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

        private void FreeTable(PaymentInfo payment, SqlConnection conn, SqlTransaction transaction)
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
