using Chapeau.Models.OrdersModels;
using Microsoft.Data.SqlClient;
using Chapeau.ViewModels;
using Chapeau.Enums;
using Chapeau.Models;

namespace Chapeau.Repositories.OrdersRepos
{
    public class OrdersRepo : IOrdersRepo
    {
        private readonly string? _connectionString;

        public OrdersRepo(IConfiguration configuration)
        {
            //get (database) connectionstring from appsettings
            _connectionString = configuration.GetConnectionString("g3project");
        }

        public Orders ReadOrder(SqlDataReader reader)
        {
            int orderID = (int)reader["OrderID"];
            int tableID = (int)reader["TableID"];
            bool isCompleted = (bool)reader["IsCompleted"];
            DateTime orderedAt = (DateTime)reader["OrderedAt"];
            string? feedback = reader["Feedback"] as string;

            return new Orders(orderID, tableID, isCompleted, orderedAt, feedback);
        }

        //Nana Yaa's Methods
        //if role = bartender get drinks (only) else get food
        string GetBaseQuery()
        {
            return @"SELECT DISTINCT O.OrderID, O.TableID, O.IsCompleted, O.OrderedAt, O.Feedback 
             FROM ORDERS AS O 
             JOIN ORDERED_ITEM AS OI ON O.OrderID = OI.OrderID
             JOIN MENU_ITEM AS M ON OI.ItemID = M.ItemID
             JOIN MENU_CARD_ITEM AS MCI ON M.ItemID = MCI.ItemID ";
        }

        //modern version of a switch-case block, maps the role to the condition. last line means everything else returns food
        string GetCardFilterForRole(Role role)
        {
            return role switch
            {
                Role.Bartender => "WHERE MCI.CardID = 3",
                _ => "WHERE MCI.CardID IN(1,2)"
            };
        }

        string QueryByIsCompleted(bool isCompleted)
        {
            if (isCompleted)
            {
                return "AND CAST(OrderedAt AS DATE) = CAST(GETDATE() AS DATE)"; //return orders from today only
            }
            return string.Empty;
        }

        string CombinedQuery(Role role, bool isCompleted)
        {
            string baseQuery = GetBaseQuery();
            string cardFilter = GetCardFilterForRole(role);
            string queryDateClause = QueryByIsCompleted(isCompleted);
            string endClause = " AND O.IsCompleted = @IsCompleted ORDER BY OrderedAt";

            return baseQuery + cardFilter + queryDateClause + endClause;
        }

        public List<Orders> GetOrdersByStatusAndRole(bool isCompleted, Role role)
        {
            try
            {
                List<Orders> orders = new List<Orders>();
                string query = CombinedQuery(role, isCompleted);
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@IsCompleted", isCompleted);
                    command.Connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        orders.Add(ReadOrder(reader));
                    }
                }
                return orders;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw new Exception($"Failure in getting the orders by role: {ex.Message}");
            }
        }

        public void ChangeOrderStatus(int orderID, bool isCompleted)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE ORDERS SET IsCompleted = @IsCompleted WHERE OrderID = @OrderID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OrderID", orderID);
                cmd.Parameters.AddWithValue("@IsCompleted", isCompleted);
                cmd.Connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Orders> GetAll()
        {
            List<Orders> orders = new List<Orders>();
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    string query = "SELECT OrderID, TableID, IsCompleted, OrderedAt, Feedback FROM ORDERS ORDER BY OrderedAt DESC";
                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        Orders order = ReadOrder(reader);
                        orders.Add(order);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw new Exception($"Failure in retrieving all orders: {ex.Message}");
            } 
            return orders;
        }

        //Hanieh Method
        public OrderSummary GetOrderSummary(int tableId)
        {
            var items = new List<OrderItemSummary>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
            SELECT 
                o.OrderID,
                mi.Name,
                oi.Quantity,
                mi.Price,
                COALESCE(at.VATRate, 0.00) AS VATRate
            FROM ORDERS o
            JOIN ORDERED_ITEM oi ON o.OrderID = oi.OrderID
            JOIN MENU_ITEM mi ON oi.ItemID = mi.ItemID
            LEFT JOIN ALCOHOL_TAX at ON mi.IsAlcoholic = at.IsAlcoholic
            WHERE o.OrderID = (
                SELECT TOP 1 OrderID
                FROM ORDERS
                WHERE TableID = @TableID AND IsCompleted = 0
                ORDER BY OrderedAt DESC
            );";

                using SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@TableID", tableId);

                connection.Open();
                int? orderId = null; // <--- new variable to capture the OrderID

                using SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    if (orderId == null)
                        orderId = reader.GetInt32(0); // <--- get OrderID from first column

                    items.Add(new OrderItemSummary
                    {
                        ItemName = reader.GetString(1),       // shifted by 1
                        Quantity = reader.GetInt32(2),
                        UnitPrice = reader.GetDecimal(3),
                        VATRate = reader.GetDecimal(4)
                    });
                }


                return new OrderSummary
                {
                    TableID = tableId,
                    OrderID = orderId ?? 0,
                    Items = items
                };
            }
        }


        //Micaela's methods
        public Orders? GetByID(int tableId)
        {
            using (SqlConnection conn = new(_connectionString))
            {
                string query = "SELECT * FROM ORDERS WHERE TableID = @TableID AND IsCompleted = 0";
                SqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@TableID", tableId);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return ReadOrder(reader);
                    }
                }
            }

            return null;
        }

        public void Add(Orders order)
        {
            using (SqlConnection conn = new(_connectionString))
            {
                string query = @"INSERT INTO ORDERS (TableID, Feedback, OrderedAt, IsCompleted)
                                 VALUES (@TableID, @Feedback, @OrderedAt, @IsCompleted)";
                SqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@TableID", order.TableID);
                cmd.Parameters.AddWithValue("@Feedback", order.Feedback ?? "");
                cmd.Parameters.AddWithValue("@OrderedAt", order.OrderedAt);
                cmd.Parameters.AddWithValue("@IsCompleted", order.IsCompleted);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Orders order)
        {
            using (SqlConnection conn = new(_connectionString))
            {
                string query = @"UPDATE ORDERS
                                 SET TableID = @TableID, Feedback = @Feedback, OrderedAt = @OrderedAt, IsCompleted = @IsCompleted 
                                 WHERE OrderID = @OrderID";
                SqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@TableID", order.TableID);
                cmd.Parameters.AddWithValue("@Feedback", order.Feedback ?? "");
                cmd.Parameters.AddWithValue("@OrderedAt", order.OrderedAt);
                cmd.Parameters.AddWithValue("@IsCompleted", order.IsCompleted);
                cmd.Parameters.AddWithValue("@OrderID", order.OrderID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(Orders order)
        {
            using (SqlConnection conn = new(_connectionString))
            {
                string query = "DELETE FROM ORDERS WHERE OrderID = @orderID";
                SqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@orderID", order.OrderID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public Orders? GetActiveOrderByTable(int tableId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
            SELECT TOP 1 OrderID, TableID, IsCompleted, OrderedAt, Feedback 
            FROM ORDERS 
            WHERE TableID = @TableID AND IsCompleted = 0 
            ORDER BY OrderedAt DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TableID", tableId);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return ReadOrder(reader);
                    }
                }
            }
            return null;
        }



        public void StartNewOrder(Orders order)
        {
            if (GetByID(order.TableID) != null)
            {
                throw new InvalidOperationException("This table already has an order");
            }
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
                    INSERT INTO [ORDERS] (TableID, OrderedAt, IsCompleted)
                    VALUES (@TableID, @OrderedAt, @IsCompleted);
                    SELECT SCOPE_IDENTITY();";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TableID", order.TableID);

                    command.Parameters.AddWithValue("@OrderedAt", order.OrderedAt);
                    command.Parameters.AddWithValue("@IsCompleted", 0);

                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null && int.TryParse(result.ToString(), out int newOrderId))
                    {
                        order.OrderID = newOrderId;
                    }
                }
            }
        }



        //Fernando's method testing drink and food statuses
        public TableOrderStatus GetTableOrderStatus(int tableId)
        {
            var status = new TableOrderStatus();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                // First check if order exists
                string orderCheck = @"
            SELECT TOP 1 OrderID 
            FROM ORDERS 
            WHERE TableID = @TableID AND IsCompleted = 0 
            ORDER BY OrderedAt DESC";

                SqlCommand checkCmd = new SqlCommand(orderCheck, connection);
                checkCmd.Parameters.AddWithValue("@TableID", tableId);

                connection.Open();
                var orderId = checkCmd.ExecuteScalar();

                if (orderId != null)
                {
                    // Existing query but add a null check for items
                    string query = @"
                SELECT 
                    oi.PrepStatus,
                    CASE 
                        WHEN mci.CardID = 3 THEN 'Drink'
                        ELSE 'Food'
                    END as ItemType
                FROM ORDERED_ITEM oi 
                JOIN MENU_ITEM mi ON oi.ItemID = mi.ItemID
                JOIN MENU_CARD_ITEM mci ON mi.ItemID = mci.ItemID
                WHERE oi.OrderID = @OrderID";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@OrderID", orderId);

                    using SqlDataReader reader = command.ExecuteReader();
                    // Rest of your existing code for reading statuses
                    while (reader.Read())
                    {
                        var prepStatus = Enum.Parse<PrepStatus>(reader["PrepStatus"].ToString());
                        var itemType = reader["ItemType"].ToString();

                        if (itemType == "Drink")
                        {
                            status.HasDrinks = true;
                            if (status.DrinkStatus == null || prepStatus > status.DrinkStatus)
                                status.DrinkStatus = prepStatus;
                        }
                        else
                        {
                            status.HasFood = true;
                            if (status.FoodStatus == null || prepStatus > status.FoodStatus)
                                status.FoodStatus = prepStatus;
                        }
                    }
                }
            }

            return status;
        }
    }
}

