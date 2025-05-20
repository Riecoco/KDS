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

                    // 1. Insert Bill
                    int billId;
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText = @"
                            INSERT INTO BILL (DateTime, TotalAmount, VatAmount, TipAmount)
                            VALUES (@DateTime, @TotalAmount, @VatAmount, @TipAmount);
                            SELECT SCOPE_IDENTITY();";
                        cmd.Parameters.AddWithValue("@DateTime", payment.PaymentDatetime);
                        cmd.Parameters.AddWithValue("@TotalAmount", payment.TotalAmount);
                        cmd.Parameters.AddWithValue("@VatAmount", payment.VATLow + payment.VATHigh);
                        cmd.Parameters.AddWithValue("@TipAmount", payment.TipAmount ?? 0);
                        billId = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    payment.BillID = billId;

                    // 2. Insert Payment
                    SqlCommand insertPayment = new SqlCommand(@"
                        INSERT INTO PAYMENT (BillID, PaymentMethod, TipAmount, PaymentDatetime)
                        VALUES (@BillID, @PaymentMethod, @TipAmount, @PaymentDatetime);", conn, transaction);

                    insertPayment.Parameters.AddWithValue("@BillID", billId);
                    insertPayment.Parameters.AddWithValue("@PaymentMethod", payment.PaymentMethod ?? (object)DBNull.Value);
                    insertPayment.Parameters.AddWithValue("@TipAmount", payment.TipAmount ?? 0);
                    insertPayment.Parameters.AddWithValue("@PaymentDatetime", payment.PaymentDatetime);
                    insertPayment.ExecuteNonQuery();

                    // 3. Mark table as free
                    SqlCommand freeTable = new SqlCommand(
                        "UPDATE [TABLES] SET Status = 'Free' WHERE TableID = @TableID", conn, transaction);
                    freeTable.Parameters.AddWithValue("@TableID", payment.TableID);
                    freeTable.ExecuteNonQuery();

                    transaction.Commit();
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Payment error: " + ex.Message);
                return false;
            }
        }
    }
}
