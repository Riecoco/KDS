using Microsoft.Data.SqlClient;
using Chapeau.Enums;
using Chapeau.Models.OrdersModels;
using System.Reflection.PortableExecutable;

namespace Chapeau.Repositories.OrdersRepos
{
    public class OrderedItemRepo : IOrderedItemRepo
    {
        private readonly string? _connectionString;
        public OrderedItemRepo(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("g3project");
        }

        //converts object to string and then converts that into enum, if it fails nothing will be returned
        private PrepStatus ParsePrepStatus(object? value)
        {
            Enum.TryParse(value?.ToString(), out PrepStatus status);
            return status;
        }

        //Filling an OrderedItem object/instance
        private Models.OrdersModels.OrderedItem ReadOrderedItems(SqlDataReader reader)
        {
            int orderedItemID = (int)reader["OrderedItemID"];
            int orderID = (int)reader["OrderID"];
            int itemID = (int)reader["ItemID"];
            int quantity = (int)reader["Quantity"];
            var status = ParsePrepStatus(reader["PrepStatus"]);
            DateTime createdAt = (DateTime)reader["CreatedAt"];
            string? note = reader["Note"] == DBNull.Value ? null : (string)reader["Note"];
            return new Models.OrdersModels.OrderedItem(orderedItemID, orderID, itemID, quantity, status, createdAt, note);
        }

        public Models.OrdersModels.OrderedItem? GetById(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = "SELECT OrderedItemID, OrderID, ItemID, Quantity, PrepStatus, CreatedAt, Note FROM ORDERED_ITEM WHERE OrderedItemID = @OrderedItemID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@OrderedItemID", id);
                    cmd.Connection.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        return ReadOrderedItems(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw new Exception($"Could not retrieve the ordered item properly: {ex.Message}");
            }
            return null;
        }

        string GetBaseQuery()
        {
            return @"SELECT OrderedItemID, OrderID, O.ItemID, Quantity, PrepStatus, CreatedAt, Note FROM ORDERED_ITEM AS O 
                         JOIN MENU_ITEM AS M ON O.ItemID = M.ItemID 
                         JOIN MENU_CARD_ITEM AS MCI ON MCI.ItemID = M.ItemID 
                            ";
        }

        // if the user is a bartender select items that only belong to CARD = "DRINKS" otherwise select the items that are lunch and dinner
        string? GetCardFilterForRole(Role role)
        {
            return role switch
            {
                Role.Bartender => "WHERE MCI.CardID = 3;",
                _ => "WHERE MCI.CardID IN(1,2);"
            };
        }

        string QueryByRole(Role role)
        {
            string? cardFilter = GetCardFilterForRole(role);

            if (cardFilter == null) return string.Empty;
            return GetBaseQuery() + cardFilter;
        }

        public List<Models.OrdersModels.OrderedItem> GetItemsByRole(Role role)
        {
            List<Models.OrdersModels.OrderedItem> items = new List<Models.OrdersModels.OrderedItem>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    SqlCommand command = new SqlCommand(QueryByRole(role), conn);
                    command.Connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        Models.OrdersModels.OrderedItem item = ReadOrderedItems(reader);
                        items.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw new Exception($"Could not get items by role: {ex.Message}");
            }
            return items;
        }

        public void ChangePrepStatus(Models.OrdersModels.OrderedItem item)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = @"UPDATE ORDERED_ITEM SET PrepStatus = @PrepStatus WHERE OrderedItemID = @OrderedItemID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@PrepStatus", item.Status.ToString());
                    cmd.Parameters.AddWithValue("@OrderedItemID", item.OrderedItemID);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw new Exception($"Error interrupted handling the request to change preparation status: {ex.Message}");
            }
        }

        public void ChangeAllPrepStatus(PrepStatus status, int orderID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE ORDERED_ITEM SET PrepStatus = @PrepStatus WHERE OrderID = @OrderID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PrepStatus", status.ToString());
                cmd.Parameters.AddWithValue("@OrderID", orderID);
                cmd.Connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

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
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw new Exception($"Error interrupted handling the request to change food course preparation status: {ex.Message}");
            }
        }
        public void Note(int orderedItemId, string note)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "UPDATE ORDERED_ITEM SET Note = @Note WHERE OrderedItemID = @OrderedItemID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Note", note ?? string.Empty);
                    command.Parameters.AddWithValue("@OrderedItemID", orderedItemId);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public decimal GetPrice(int orderId)
        {
            decimal total = 0m;
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
            SELECT SUM(m.Price * oi.Quantity) AS TotalPrice
            FROM ORDERED_ITEM oi
            INNER JOIN MENU_ITEM m ON oi.ItemID = m.ItemID
            WHERE oi.OrderID = @OrderID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderID", orderId);
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != DBNull.Value && result != null)
                    {
                        total = Convert.ToDecimal(result);
                    }
                }
            }
            return total;
        }

        public void Update(OrderedItem item)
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


        public void Delete(OrderedItem item)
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

        public void UpdatedQuantity(OrderedItem item)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string insertQuery = @"
                            INSERT INTO ORDERED_ITEM (OrderID, ItemID, Quantity)
                            VALUES (@OrderID, @ItemID, @Quantity)";

                using (SqlCommand insertCmd = new SqlCommand(insertQuery, connection))
                {
                    insertCmd.Parameters.AddWithValue("@OrderID", item.OrderID);
                    insertCmd.Parameters.AddWithValue("@ItemID", item.ItemID);
                    insertCmd.Parameters.AddWithValue("@Quantity", item.Quantity);

                    insertCmd.ExecuteNonQuery();
                }
            }
        }

        public List<OrderedItem> GetByOrderId(int orderId)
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
                        WHERE oi.OrderID = @OrderID)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OrderID", orderId);
                conn.Open();
                using SqlDataReader reader = cmd.ExecuteReader();
                {
                    return ParseQuery(reader);
                }
            }
        }

        public List<OrderedItem> GetByTableId(int tableId)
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
                        ORDER BY o.OrderedAt DESC)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@tableID", tableId);
                conn.Open();
                using SqlDataReader reader = cmd.ExecuteReader();
                {
                    return ParseQuery(reader);
                }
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

        public void RemoveAllItemsFromOrder(int orderId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM ORDERED_ITEM WHERE OrderID = @OrderID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderID", orderId);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
        public void Add(OrderedItem item)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string checkQuery = @"
                    SELECT Quantity FROM ORDERED_ITEM 
                    WHERE OrderID = @OrderID AND ItemID = @ItemID";

                using (SqlCommand checkCmd = new SqlCommand(checkQuery, connection))
                {
                    checkCmd.Parameters.AddWithValue("@OrderID", item.OrderID);
                    checkCmd.Parameters.AddWithValue("@ItemID", item.ItemID);

                    connection.Open();
                    object result = checkCmd.ExecuteScalar();

                    if (result != null)
                    {
                        int currentQty = (int)result;
                        Update(item);
                    }
                    else
                    {
                        UpdatedQuantity(item);
                    }
                    connection.Close();
                }
            }
        }


    }
}
