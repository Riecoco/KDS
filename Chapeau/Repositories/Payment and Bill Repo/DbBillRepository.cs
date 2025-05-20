using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Chapeau.Models;

namespace Chapeau.Repositories.Payment_and_Bill_Repo
{
    public class DbBillRepository : IBillRepository
    {

        private readonly string _connectionString;

        public DbBillRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public int CreateBill(PaymentInfo payment)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                SqlCommand insertBill = new SqlCommand(@"
                    INSERT INTO BILL (DateTime, TotalAmount, VatAmount, TipAmount)
                    VALUES (@DateTime, @TotalAmount, @VatAmount, @TipAmount);
                    SELECT SCOPE_IDENTITY();", conn);

                insertBill.Parameters.AddWithValue("@DateTime", payment.PaymentDatetime);
                insertBill.Parameters.AddWithValue("@TotalAmount", payment.TotalAmount);
                insertBill.Parameters.AddWithValue("@VatAmount", payment.VATLow + payment.VATHigh);
                insertBill.Parameters.AddWithValue("@TipAmount", payment.TipAmount ?? 0);

                return Convert.ToInt32(insertBill.ExecuteScalar());
            }
        }

    }
}
