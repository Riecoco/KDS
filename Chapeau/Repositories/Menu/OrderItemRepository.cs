using Chapeau.Models;

using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;

namespace Chapeau.Repositories
{
    public class OrderItemRepository : IOrderedItem
    {
        private readonly string? _connectionString;

        public OrderItemRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("g3project");
        }

        public OrderedItem ReadOrderItem(SqlDataReader reader)
        {
            int OrderedItemId = (int)reader["OrderedItemID"];
            int OrderID = (int)reader["OrderID"];
            int ItemId = (int)reader["ItemID"];
            PrepStatus Prepstatus = Enum.Parse<PrepStatus>(reader["PrepStatus"].ToString());
            DateTime CreatedAt = (DateTime)reader["CreatedAt"];
            int Quantity = (int)reader["Quantity"];
            return new OrderedItem(OrderedItemId, OrderID, ItemId, Prepstatus, CreatedAt, Quantity);
        }

        public List<OrderedItem> GetAll()
        {
            var items = new List<OrderedItem>();

            using (var connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM OrderedItem";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(ReadOrderItem(reader));
                    }
                }
            }

            return items;
        }

        public OrderedItem? GetByID(int orderedItemId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM OrderedItem WHERE OrderedItemID = @OrderedItemID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@OrderedItemID", orderedItemId);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return ReadOrderItem(reader);
                    }
                }
            }

            return null;
        }

        public void Add(OrderedItem item)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                if (!CanServe(item.ItemID, item.Quantity))
                {
                    throw new InvalidOperationException($"There is no enough stock for {item.ItemID}.");
                }

                string checkQuery = "SELECT * FROM OrderedItem WHERE OrderID = @OrderID AND ItemID = @ItemID";
                SqlCommand checkCmd = new SqlCommand(checkQuery, connection);
                checkCmd.Parameters.AddWithValue("@OrderID", item.OrderID);
                checkCmd.Parameters.AddWithValue("@ItemID", item.ItemID);

                using (SqlDataReader reader = checkCmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int existingId = (int)reader["OrderedItemID"];
                        int currentQty = (int)reader["Quantity"];
                        reader.Close();

                        string updateQuery = "UPDATE OrderedItem SET Quantity = @Quantity WHERE OrderedItemID = @OrderedItemID";
                        SqlCommand updateCmd = new SqlCommand(updateQuery, connection);
                        updateCmd.Parameters.AddWithValue("@Quantity", currentQty + item.Quantity);
                        updateCmd.Parameters.AddWithValue("@OrderedItemID", existingId);
                        updateCmd.ExecuteNonQuery();
                    }
                    else
                    {
                        reader.Close();
                        string insertQuery = @"INSERT INTO OrderedItem (OrderID, ItemID, PrepStatus, CreatedAt, Quantity)
                                       VALUES (@OrderID, @ItemID, @PrepStatus, @CreatedAt, @Quantity)";
                        SqlCommand insertCmd = new SqlCommand(insertQuery, connection);
                        insertCmd.Parameters.AddWithValue("@OrderID", item.OrderID);
                        insertCmd.Parameters.AddWithValue("@ItemID", item.ItemID);
                        insertCmd.Parameters.AddWithValue("@PrepStatus", item.PrepStatus.ToString());
                        insertCmd.Parameters.AddWithValue("@CreatedAt", item.CreatedAt);
                        insertCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                        insertCmd.ExecuteNonQuery();
                    }

                    int remainingStock = UpdateStock(item.ItemID, item.Quantity);
                    if (remainingStock <= 10)
                    {
                        throw new InvalidOperationException($"Warning: Stock for item {item.ItemID} is low ({remainingStock} left).");
                    }
                }
            }
        }
        

        public void Update(OrderedItem item)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE OrderedItem 
                                 SET OrderID = @OrderID, ItemID = @ItemID, PrepStatus = @PrepStatus, 
                                     CreatedAt = @createdAt, Quantity = @quantity
                                 WHERE OrderedItemID = @OrderedItemID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@OrderID", item.OrderID);
                command.Parameters.AddWithValue("@ItemID", item.ItemID);
                command.Parameters.AddWithValue("@PrepStatus", item.PrepStatus.ToString());
                command.Parameters.AddWithValue("@CreatedAt", item.CreatedAt);
                command.Parameters.AddWithValue("@Quantity", item.Quantity);
                command.Parameters.AddWithValue("@OrderedItemID", item.OrderedItemID);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
        public int UpdateStock(int itemId, int quantity)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

               
                string updateQuery = "UPDATE MenuItems SET Stock = Stock - @Quantity WHERE ItemID = @ItemId";
                SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                updateCmd.Parameters.AddWithValue("@Quantity", quantity);
                updateCmd.Parameters.AddWithValue("@ItemId", itemId);
                updateCmd.ExecuteNonQuery();

                string selectQuery = "SELECT Stock FROM MenuItems WHERE ItemID = @ItemId";
                SqlCommand selectCmd = new SqlCommand(selectQuery, conn);
                selectCmd.Parameters.AddWithValue("@ItemId", itemId);
                int currentStock = (int)selectCmd.ExecuteScalar();

                return currentStock;
            }
        }

        public void Delete(OrderedItem item)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM OrderedItem WHERE OrderedItemID = @id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@OrderedItemID", item.OrderedItemID);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }




        public bool CanServe(int itemId, int quantity)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();

            using SqlCommand cmd = new SqlCommand("SELECT Stock FROM MenuItems WHERE ItemID = @ItemId", conn);
            cmd.Parameters.AddWithValue("@ItemId", itemId);

            int currentStock = (int?)cmd.ExecuteScalar() ?? 0;
            return currentStock >= quantity;
        }


    }
}

