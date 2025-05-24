using Chapeau.Models.OrdersModels;
using Microsoft.Data.SqlClient;
using Chapeau.ViewModels;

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

        private Orders ReadOrders(SqlDataReader reader)
        {
            int orderID = (int)reader["OrderID"];
            int tableID = (int)reader["TableID"];
            bool isCompleted = (bool)reader["IsCompleted"];
            DateTime orderedAt = (DateTime)reader["OrderedAt"];
            string? feedback = reader["Feedback"] as string;

            return new Orders(orderID, tableID, isCompleted, orderedAt, feedback);
        }

        //Nana Yaa's Methods
        public List<Orders> GetAll()
        {
            List<Orders> orders = new List<Orders>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT OrderID, TableID, IsCompleted, OrderedAt, Feedback FROM ORDERS ORDER BY OrderedAt DESC";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Orders order = ReadOrders(reader);
                    orders.Add(order);
                }
            }
            return orders;
        }

        //orders that have lunch or dinner items should not be shown
        private string GetBaseQuery()
        {
            return @"SELECT DISTINCT O.OrderID, O.TableID, O.IsCompleted, O.OrderedAt, O.Feedback 
             FROM ORDERS AS O 
             JOIN ORDERED_ITEM AS OI ON O.OrderID = OI.OrderID
             JOIN MENU_ITEM AS M ON OI.ItemID = M.ItemID
             JOIN MENU_CARD_ITEM AS MCI ON M.ItemID = MCI.ItemID ";
        }

        //modern version of a switch-case block, maps the role to the condition. last line means everything else returns null.
        private string? GetCardFilterForRole(string role)
        {
            return role switch
            {
                "Bartender" => "WHERE MCI.CardID = 3",
                "Chef" => "WHERE MCI.CardID IN(1,2)",
                _ => null
            };
        }

        private string QueryByRoleAndStatus(string role)
        {
            string baseQuery = GetBaseQuery();
            string? cardFilter = GetCardFilterForRole(role);
            string orderClause = " ORDER BY OrderedAt DESC;";

            if (cardFilter == null) return string.Empty;

            return baseQuery + cardFilter + orderClause;
        }

        public List<Orders> GetOrdersByStatusAndRole(bool isCompleted, string role)
        {
            List<Orders> orders = new List<Orders>();
            string query = QueryByRoleAndStatus(role);
            if (string.IsNullOrEmpty(query))
                return orders;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@IsCompleted", isCompleted);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Orders order = ReadOrders(reader);
                    orders.Add(order);
                }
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
                        WHERE TableID = @TableID AND IsCompleted = 0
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

        //Micaela's methods
        public Orders? GetByID(int tableId)
        {
            using (SqlConnection conn = new(_connectionString))
            {
                string query = "SELECT * FROM [Order] WHERE TableID = @TableID AND OrderStatus = 'Uncomplete'";
                SqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@TableID", tableId);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return ReadOrders(reader);
                    }
                }
            }

            return null;
        }

        public void Add(Orders order)
        {
            using (SqlConnection conn = new(_connectionString))
            {
                string query = @"INSERT INTO [Order] (TableID, Feedback, OrderedAt, OrderStatus)
                                 VALUES (@TableID, @Feedback, @OrderedAt, @OrderStatus)";
                SqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@TableID", order.TableID);
                cmd.Parameters.AddWithValue("@Feedback", order.Feedback ?? "");
                cmd.Parameters.AddWithValue("@OrderedAt", order.OrderedAt);
                //cmd.Parameters.AddWithValue("@OrderStatus", order.OrderSatus.ToString());
                cmd.Parameters.AddWithValue("@IsCompleted", order.IsCompleted);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Orders order)
        {
            using (SqlConnection conn = new(_connectionString))
            {
                string query = @"UPDATE [Order] 
                                 SET TableID = @TableID, Feedback = @Feedback, OrderedAt = @OrderedAt, OrderStatus = @status 
                                 WHERE OrderID = @OrderID";
                SqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@TableID", order.TableID);
                cmd.Parameters.AddWithValue("@Feedback", order.Feedback ?? "");
                cmd.Parameters.AddWithValue("@OrderedAt", order.OrderedAt);
                //cmd.Parameters.AddWithValue("@OrderStatus", order.OrderSatus.ToString());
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
                string query = "DELETE FROM [Order] WHERE OrderID = @orderID";
                SqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@orderID", order.OrderID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}

