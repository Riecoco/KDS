using System;
using System.Collections.Generic;
using Chapeau.ViewModels;
using Microsoft.Data.SqlClient;
using Chapeau.Models;

namespace Chapeau.Repositories
{
    public class DbOrdersRepository : IDbOrderRepository
    {
        private readonly string _connectionString;

        public DbOrdersRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

    

        public OrderSummary GetOrderSummary(int tableId)
        {
            List<OrderItemSummary> items = new List<OrderItemSummary>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
                    SELECT 
                        mi.Name,
                        COUNT(*) AS Quantity,
                        mi.Price,
                        at.VATRate
                    FROM ORDERS o
                    JOIN ORDERED_ITEM oi ON o.OrderID = oi.OrderID
                    JOIN MENU_ITEM mi ON oi.ItemID = mi.ItemID
                    JOIN ALCOHOL_TAX at ON mi.IsAlcoholic = at.IsAlcoholic
                    WHERE o.TableID = @TableID
                    GROUP BY mi.Name, mi.Price, at.VATRate";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@TableID", tableId);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    string itemName = reader.GetString(0);
                    int quantity = reader.GetInt32(1);
                    decimal price = reader.GetDecimal(2);
                    decimal vatRate = reader.GetDecimal(3);

                    items.Add(new OrderItemSummary
                    {
                        ItemName = itemName,
                        Quantity = quantity,
                        UnitPrice = price,
                        VATRate = vatRate
                    });
                }

                reader.Close();
            }

            return new OrderSummary
            {
                TableID = tableId,
                Items = items
            };

        }
        public bool FinishPayment(PaymentInfo payment)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();

                    Console.WriteLine("✅ Database connection opened.");

                    // 1. Insert new BILL record
                    Console.WriteLine("Preparing to insert BILL record...");
                    SqlCommand insertBill = new SqlCommand(@"
                INSERT INTO BILL (DateTime, TotalAmount, VatAmount, TipAmount)
                VALUES (@DateTime, @TotalAmount, @VatAmount, @TipAmount);
                SELECT SCOPE_IDENTITY();", conn, transaction);

                    insertBill.Parameters.AddWithValue("@DateTime", payment.PaymentDatetime);
                    insertBill.Parameters.AddWithValue("@TotalAmount", payment.TotalAmount);
                    insertBill.Parameters.AddWithValue("@VatAmount", payment.VATLow + payment.VATHigh);
                    insertBill.Parameters.AddWithValue("@TipAmount", payment.TipAmount ?? 0);

                    Console.WriteLine("Executing BILL insert...");
                    int newBillId = Convert.ToInt32(insertBill.ExecuteScalar());
                    Console.WriteLine($"✅ BILL record inserted with BillID: {newBillId}");

                    payment.BillID = newBillId;

                    // 2. Insert PAYMENT record (without PaymentStatus)
                    Console.WriteLine("Preparing to insert PAYMENT record...");
                    SqlCommand insertPayment = new SqlCommand(@"
                INSERT INTO PAYMENT (BillID, PaymentMethod, TipAmount, PaymentDatetime)
                VALUES (@BillID, @PaymentMethod, @TipAmount, @PaymentDatetime);", conn, transaction);

                    insertPayment.Parameters.AddWithValue("@BillID", payment.BillID);
                    insertPayment.Parameters.AddWithValue("@PaymentMethod", payment.PaymentMethod ?? (object)DBNull.Value);
                    insertPayment.Parameters.AddWithValue("@TipAmount", payment.TipAmount ?? 0);
                    insertPayment.Parameters.AddWithValue("@PaymentDatetime", payment.PaymentDatetime);

                    Console.WriteLine("Executing PAYMENT insert...");
                    insertPayment.ExecuteNonQuery();
                    Console.WriteLine("✅ PAYMENT record inserted.");

                    // 3. Mark the table as free (always do it now, no PaymentStatus check)
                    Console.WriteLine($"Preparing to mark table {payment.TableID} as free...");
                    SqlCommand freeTable = new SqlCommand(
                        "UPDATE [TABLES] SET Status = 'Free' WHERE TableID = @TableID", conn, transaction);

                    freeTable.Parameters.AddWithValue("@TableID", payment.TableID);
                    freeTable.ExecuteNonQuery();
                    Console.WriteLine($"✅ Table {payment.TableID} marked as free.");

                    // 4. Commit all DB changes
                    Console.WriteLine("Committing transaction...");
                    transaction.Commit();
                    Console.WriteLine("✅ Transaction committed.");
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ DB ERROR in FinishPayment: " + ex.Message);
                Console.WriteLine("Stack Trace: " + ex.StackTrace);
                return false;
            }
        }
    }
}

