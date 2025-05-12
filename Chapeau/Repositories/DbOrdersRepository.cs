using System;
using System.Collections.Generic;
using Chapeau.ViewModels;
using System.Data.SqlClient;

namespace Chapeau.Repositories
{
    public class DbOrdersRepository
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
    }
}
