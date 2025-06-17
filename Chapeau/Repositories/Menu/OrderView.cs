//using Chapeau.Models;
//using Microsoft.Data.SqlClient;
//using Microsoft.AspNetCore.Mvc;
//using System.Data;
//using Chapeau.Enums;

//namespace Chapeau.Repositories
//{
//    public class OrderView : IOrderView
//    {
//        private readonly string? _connectionString;

//        public OrderView(IConfiguration configuration)
//        {
//            _connectionString = configuration.GetConnectionString("g3project");
//        }

//        public OrderViewModel? ReadOrderView(SqlDataReader reader)
//        {
//            int ItemID = (int)reader["ItemID"];
//            string Name = (string)reader["Name"];
//            int Stock = (int)reader["Stock"];

//            var categoryValue = reader["Category"].ToString()?.Replace("/", "_or_");
//            Category Category = Enum.TryParse(categoryValue, out Category parsedCategory)
//                ? parsedCategory
//                : throw new InvalidOperationException("Invalid category");

//            Serving_Type ServingType = Enum.Parse<Serving_Type>(reader["ServingType"].ToString());
//            decimal Price = (decimal)reader["Price"];
//            int TableID = (int)reader["TableID"];
//            int TableNr = (int)reader["TableNr"];

//            Status Status = Enum.Parse<Status>(reader["Status"]?.ToString() ?? throw new InvalidOperationException("Status cannot be null"));
//            int OrderID = (int)reader["OrderID"];
//            DateTime OrderAt = (DateTime)reader["OrderedAt"];
//            int OrderedItemId = (int)reader["OrderedItemID"];
//            int Quantity = (int)reader["Quantity"];

//            return new OrderViewModel(ItemID, Name, Stock, Category, ServingType, Price, TableID, TableNr, Status, OrderID, OrderAt, OrderedItemId, Quantity);
//        }

//        public List<OrderViewModel> GetAll()
//        {
//            List<OrderViewModel> viewModel = new List<OrderViewModel>();

//            using (SqlConnection connection = new SqlConnection(_connectionString))
//            {
//                string query = "SELECT * FROM vw_OrderDetails";
//                SqlCommand command = new SqlCommand(query, connection);
//                connection.Open();

//                using (SqlDataReader reader = command.ExecuteReader())
//                {
//                    while (reader.Read())
//                    {
//                        viewModel.Add(ReadOrderView(reader));
//                    }
//                }
//            }

//            return viewModel;
//        }

//        public void StartNewOrder(OrderViewModel orderView)
//        {
//            if (TableHasOrder(orderView.TableID))
//            {
//                throw new InvalidOperationException("This table already has an order");
//            }
//            using (SqlConnection connection = new SqlConnection(_connectionString))
//            {
//                string query = @"
//                    INSERT INTO [ORDER] (TableID, Status, OrderedAt)
//                    VALUES (@TableID, @Status, @OrderedAt);
//                    SELECT SCOPE_IDENTITY();";

//                using (SqlCommand command = new SqlCommand(query, connection))
//                {
//                    command.Parameters.AddWithValue("@TableID", orderView.TableID);
//                    command.Parameters.AddWithValue("@Status", orderView.Status.ToString());
//                    command.Parameters.AddWithValue("@OrderedAt", orderView.OrderedAt);

//                    connection.Open();
//                    object result = command.ExecuteScalar();
//                    if (result != null && int.TryParse(result.ToString(), out int newOrderId))
//                    {
//                        orderView.OrderID = newOrderId;
//                    }
//                }
//            }
//        }

//        public void Add(OrderViewModel orderView)
//        {
//            using (SqlConnection connection = new SqlConnection(_connectionString))
//            {
//                string checkQuery = @"
//                    SELECT Quantity FROM ORDERED_ITEM 
//                    WHERE OrderID = @OrderID AND ItemID = @ItemID";

//                using (SqlCommand checkCmd = new SqlCommand(checkQuery, connection))
//                {
//                    checkCmd.Parameters.AddWithValue("@OrderID", orderView.OrderID);
//                    checkCmd.Parameters.AddWithValue("@ItemID", orderView.ItemID);

//                    connection.Open();
//                    object result = checkCmd.ExecuteScalar();

//                    if (result != null)
//                    {
//                        int currentQty = (int)result;
//                        string updateQuery = @"
//                            UPDATE ORDERED_ITEM
//                            SET Quantity = @Quantity
//                            WHERE OrderID = @OrderID AND ItemID = @ItemID";

//                        using (SqlCommand updateCmd = new SqlCommand(updateQuery, connection))
//                        {
//                            updateCmd.Parameters.AddWithValue("@Quantity", currentQty + orderView.Quantity);
//                            updateCmd.Parameters.AddWithValue("@OrderID", orderView.OrderID);
//                            updateCmd.Parameters.AddWithValue("@ItemID", orderView.ItemID);

//                            updateCmd.ExecuteNonQuery();
//                        }
//                    }
//                    else
//                    {
//                        string insertQuery = @"
//                            INSERT INTO ORDERED_ITEM (OrderID, ItemID, Quantity)
//                            VALUES (@OrderID, @ItemID, @Quantity)";

//                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, connection))
//                        {
//                            insertCmd.Parameters.AddWithValue("@OrderID", orderView.OrderID);
//                            insertCmd.Parameters.AddWithValue("@ItemID", orderView.ItemID);
//                            insertCmd.Parameters.AddWithValue("@Quantity", orderView.Quantity);

//                            insertCmd.ExecuteNonQuery();
//                        }
//                    }
//                }
//            }
//        }

//        public void Update(OrderViewModel orderView)
//        {
//            using (SqlConnection connection = new SqlConnection(_connectionString))
//            {
//                string query = @"
//                    UPDATE ORDERED_ITEM
//                    SET Quantity = @Quantity
//                    WHERE OrderedItemID = @OrderedItemID";

//                using (SqlCommand command = new SqlCommand(query, connection))
//                {
//                    command.Parameters.AddWithValue("@Quantity", orderView.Quantity);
//                    command.Parameters.AddWithValue("@OrderedItemID", orderView.OrderdItemID);

//                    connection.Open();
//                    command.ExecuteNonQuery();
//                }
//            }
//        }

//        public void Delete(OrderViewModel orderView)
//        {
//            using (SqlConnection connection = new SqlConnection(_connectionString))
//            {
//                string query = "DELETE FROM ORDERED_ITEM WHERE OrderedItemID = @OrderedItemID";

//                using (SqlCommand command = new SqlCommand(query, connection))
//                {
//                    command.Parameters.AddWithValue("@OrderedItemID", orderView.OrderdItemID);

//                    connection.Open();
//                    command.ExecuteNonQuery();
//                }
//            }
//        }

//        public decimal GetPrice()
//        {
//            decimal total = 0m;
//            using (SqlConnection connection = new SqlConnection(_connectionString))
//            {
//                string query = @"
//                    SELECT SUM(m.Price * oi.Quantity) AS TotalPrice
//                    FROM ORDERED_ITEM oi
//                    INNER JOIN MENU m ON oi.ItemID = m.ItemID";
//                using (SqlCommand command = new SqlCommand(query, connection))
//                {
//                    connection.Open();
//                    object result = command.ExecuteScalar();
//                    if (result != DBNull.Value && result != null)
//                    {
//                        total = Convert.ToDecimal(result);
//                    }
//                }
//            }
//            return total;
//        }
//    }
//}
