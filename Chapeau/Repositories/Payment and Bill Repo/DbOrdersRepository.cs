using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Chapeau.ViewModels;
using Microsoft.Extensions.Configuration;

namespace Chapeau.Repositories.Payment_and_Bill_Repo
{
    public class DbOrdersRepository : IDbOrderRepository
    {
        private readonly string _connectionString;

        public DbOrdersRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("g3project");
        }

        public OrderSummary GetOrderSummary(int tableId)
        {
            var items = new List<OrderItemSummary>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
                    SELECT 
                        mi.Name,
                        oi.Quantity,
                        mi.Price,
                        COALESCE(at.VATRate, 0.00) AS VATRate
                    FROM ORDERS o
                    JOIN ORDERED_ITEM oi ON o.OrderID = oi.OrderID
                    JOIN MENU_ITEM mi ON oi.ItemID = mi.ItemID
                    LEFT JOIN DRINK_DETAILS dd ON mi.ItemID = dd.MenuItemID
                    LEFT JOIN ALCOHOL_TAX at ON dd.IsAlcoholic = at.IsAlcoholic
                    WHERE o.OrderID = (
                        SELECT TOP 1 OrderID
                        FROM ORDERS
                        WHERE TableID = @TableID AND OrderStatus = 'Uncompleted'
                        ORDER BY OrderedAt DESC
                    );";

                using SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@TableID", tableId);

                connection.Open();
                using SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    items.Add(new OrderItemSummary
                    {
                        ItemName = reader.GetString(0),
                        Quantity = reader.GetInt32(1),
                        UnitPrice = reader.GetDecimal(2),
                        VATRate = reader.GetDecimal(3)
                    });
                }
            }

            return new OrderSummary
            {
                TableID = tableId,
                Items = items
            };
        }
    }
}
