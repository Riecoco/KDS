using Chapeau.Enums;
using Chapeau.Models.OrdersModels;
using Microsoft.Data.SqlClient;

namespace Chapeau.Repositories.OrdersRepos
{
    public class OrderItemRepository :  IOrderItemRepository
    {
        private readonly string? _connectionString;

        public OrderItemRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("g3project");
        }

        //using a representative OrderItem
        public void ChangeItemStatus(OrderItem orderItem)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "UPDATE ORDERED_ITEM SET PrepStatus = @PrepStatus WHERE OrderedItemID = @OrderedItemID";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                cmd.Parameters.AddWithValue("@PrepStatus", orderItem.Status.ToString());
                cmd.Parameters.AddWithValue("@OrderedItemID", orderItem.OrderedItemID);
                if (cmd.ExecuteNonQuery() != 1)
                {
                    throw new Exception($"Could not change the preparation status for item #{orderItem.OrderedItemID}");
                }
            }
        }
        public void ChangeCourseStatus(OrderItem orderItem)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                if (orderItem.MenuItem != null)
                {
                    string query = @"UPDATE OI SET PrepStatus = @PrepStatus 
                                 FROM ORDERED_ITEM AS OI 
                                 JOIN MENU_CARD_ITEM AS MCI ON OI.ItemID = MCI.ItemID 
                                 WHERE OI.Course = @Course AND MCI.CardID = @Card";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();
                    cmd.Parameters.AddWithValue("@PrepStatus", orderItem.Status.ToString());
                    cmd.Parameters.AddWithValue("@Course", orderItem.Course.ToString());
                    cmd.Parameters.AddWithValue("@Card", (int)orderItem.MenuItem.Card);
                    if (cmd.ExecuteNonQuery() < 1)
                    {
                        throw new Exception($"Unsuccessful status change for {orderItem.Course} to {orderItem.Status} for {orderItem.MenuItem.Card} items");
                    }
                }
                else throw new Exception("MenuItem value is null");
            }
        }

        public void ChangeOrderStatus(OrderItem orderItem)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                if (orderItem.MenuItem != null)
                {
                    string query = @"UPDATE OI SET PrepStatus = @PrepStatus 
                                     FROM ORDERED_ITEM AS OI 
                                     JOIN MENU_CARD_ITEM AS MCI ON OI.ItemID = MCI.ItemID 
                                     WHERE OI.OrderID = @OrderID AND MCI.CardID = @Card";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();
                    cmd.Parameters.AddWithValue("@PrepStatus", orderItem.Status.ToString());
                    cmd.Parameters.AddWithValue("@OrderID", orderItem.OrderID);
                    cmd.Parameters.AddWithValue("@Card", (int)orderItem.MenuItem.Card);
                    if (cmd.ExecuteNonQuery() < 1)
                    {
                        throw new Exception($"Unsuccessful status change for {orderItem.OrderID} to {orderItem.Status} for {orderItem.MenuItem.Card} items");
                    }
                }
                else throw new Exception("MenuItem value is null");
            }
        }

        //FERNANDO'S CODE
        string GetFCPSQuery()
        {
            return @"UPDATE O
                     SET O.PrepStatus = @Status
                     FROM ORDERED_ITEM AS O
                     JOIN MENU_ITEM AS M ON O.ItemID = M.ItemID
                     WHERE O.OrderID = @OrderID 
                     AND M.Category = @category";
        }

        public void ChangeFoodCoursePrepStatus(int orderID, Category category, PrepStatus status)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = GetFCPSQuery();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Connection.Open();
                    cmd.Parameters.AddWithValue("@Category", category.ToString());
                    cmd.Parameters.AddWithValue("@OrderID", orderID.ToString());
                    cmd.Parameters.AddWithValue("@Status", status.ToString());
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw new Exception($"Error interrupted handling the request to change food course preparation status: {ex.Message}");
            }
        }

        //MICAELA'S CODE
        public void Update(OrderedItem item)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    string query = @"
                    UPDATE ORDERED_ITEM
                    SET Quantity = @Quantity,
                    Note = @Note,
                    PrepStatus = @PrepStatus,
                    Name = @Name,
                    Price = @Price
                    WHERE OrderedItemID = @OrderedItemID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Quantity", item.Quantity);
                        command.Parameters.AddWithValue("@Note", item.Note ?? string.Empty);
                        command.Parameters.AddWithValue("@PrepStatus", item.Status.ToString());
                        command.Parameters.AddWithValue("@Name", item.Name);
                        command.Parameters.AddWithValue("@Price", item.Price);
                        command.Parameters.AddWithValue("@OrderedItemID", item.OrderedItemID);

                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                // Log SQL-specific errors
                Console.WriteLine($"SQL Error while updating item {item.OrderedItemID}: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                // Log general unexpected errors
                Console.WriteLine($"Unexpected error while updating item {item.OrderedItemID}: {ex.Message}");
                throw;
            }
        }



        public void Delete(OrderedItem item)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    string query = "DELETE FROM ORDERED_ITEM WHERE OrderedItemID = @OrderedItemID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@OrderedItemID", item.OrderedItemID);

                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL error while deleting ordered item ID {item.OrderedItemID}: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while deleting ordered item ID {item.OrderedItemID}: {ex.Message}");
                throw;
            }
        }



        //is here cause the controller
        public List<OrderedItem> GetByOrderId(int orderId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = @"
                    SELECT 
                        oi.OrderedItemID,
                        oi.OrderID,
                        oi.ItemID,
                        mi.Name,
                        mi.Price,
                        oi.PrepStatus,
                        oi.CreatedAt,
                        oi.Quantity,
                        oi.Note
                    FROM ORDERED_ITEM oi
                    JOIN MENU_ITEM mi ON oi.ItemID = mi.ItemID
                    WHERE oi.OrderID = @OrderID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@OrderID", orderId);
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            return ParseQuery(reader);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL error while retrieving ordered items for order {orderId}: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while retrieving ordered items for order {orderId}: {ex.Message}");
                throw;
            }
        }


        public List<OrderedItem> GetByTableId(int tableId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = @"
                    SELECT 
                        oi.OrderedItemID,
                        oi.OrderID,
                        oi.ItemID,
                        mi.Name,
                        mi.Price,
                        oi.PrepStatus,
                        oi.CreatedAt,
                        oi.Quantity,
                        oi.Note
                    FROM ORDERED_ITEM oi
                    JOIN MENU_ITEM mi ON oi.ItemID = mi.ItemID
                    WHERE oi.OrderID = (
                        SELECT TOP 1 o.OrderID
                        FROM ORDERS o
                        WHERE o.TableID = @TableID AND (o.IsCompleted IS NULL OR o.IsCompleted = 0)
                        ORDER BY o.OrderedAt DESC
                    )";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@tableID", tableId);
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            return ParseQuery(reader);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL error while retrieving ordered items for table {tableId}: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while retrieving ordered items for table {tableId}: {ex.Message}");
                throw;
            }
        }


        private List<OrderedItem> ParseQuery(SqlDataReader reader)
        {
            List<OrderedItem> items = new List<OrderedItem>();
            while (reader.Read())
            {
                items.Add(new OrderedItem
                {
                    OrderedItemID = reader.GetInt32(0),
                    OrderID = reader.GetInt32(1),
                    ItemID = reader.GetInt32(2),
                    Name = reader.GetString(3),
                    Price = reader.GetDecimal(4),
                    Status = Enum.Parse<PrepStatus>(reader.GetString(5)),
                    CreatedAt = reader.GetDateTime(6),
                    Quantity = reader.GetInt32(7),
                    Note = reader.IsDBNull(8) ? null : reader.GetString(8)
                });
            }
            return items;
        }

        public void AddNewItem(OrderedItem item)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    string query = @"
                INSERT INTO ORDERED_ITEM 
                (OrderID, ItemID, Quantity, PrepStatus, CreatedAt, Note)
                VALUES 
                (@OrderID, @ItemID, @Quantity, @PrepStatus, @CreatedAt, @Note)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@OrderID", item.OrderID);
                        command.Parameters.AddWithValue("@ItemID", item.ItemID);
                        command.Parameters.AddWithValue("@Quantity", item.Quantity);
                        command.Parameters.AddWithValue("@PrepStatus", item.Status.ToString());
                        command.Parameters.AddWithValue("@CreatedAt", item.CreatedAt);
                        command.Parameters.AddWithValue("@Note", item.Note ?? string.Empty);

                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                // Log or handle SQL-specific exceptions
                Console.WriteLine($"SQL Error while adding item to order {item.OrderID}: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                // Log or handle general errors
                Console.WriteLine($"Unexpected error while adding item to order {item.OrderID}: {ex.Message}");
                throw;
            }
        }
    }
}
