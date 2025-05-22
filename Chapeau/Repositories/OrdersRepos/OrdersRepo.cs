using Chapeau.Models.OrdersModels;
using Microsoft.Data.SqlClient;
namespace Chapeau.Repositories.OrdersRepos;

using Chapeau.ViewModels;

public class OrdersRepo : IOrdersRepo
{
    private readonly string? _connectionString;

    public OrdersRepo(IConfiguration configuration)
    {
<<<<<<< Updated upstream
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
            OrderStatus status;
            Enum.TryParse(reader["OrderStatus"].ToString(), out status);
            DateTime orderedAt = (DateTime)reader["OrderedAt"];
            string? feedback = (string)reader["Feedback"];

            return new Orders(orderID, tableID, status, orderedAt, feedback);
        }

        public List<Orders> GetAll()
        {
            List<Orders> orders = new List<Orders>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT OrderID, TableID, OrderStatus, OrderedAt, Feedback FROM ORDERS ORDER BY OrderedAt DESC";
                SqlCommand command = new SqlCommand(query, connection);
                command.Connection.Open();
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
        string GetBaseQuery()
        {
            return @"SELECT DISTINCT O.OrderID, O.TableID, O.OrderStatus, O.OrderedAt, O.Feedback 
             FROM ORDERS AS O 
             JOIN ORDERED_ITEM AS OI ON O.OrderID = OI.OrderID
             JOIN MENU_ITEM AS M ON OI.ItemID = M.ItemID
             JOIN MENU_CARD_ITEM AS MCI ON M.ItemID = MCI.ItemID ";
        }

        //mordern version of a switch-case block, maps the role to the condition. last line means everything else returns null.
        string? GetCardFilterForRole(string role)
        {
            return role switch
            {
                "Bartender" => "WHERE MCI.CardID = 3",
                "Chef" => "WHERE MCI.CardID IN(1,2)",
                _ => null
            };
        }

        string QueryByRoleAndStatus(string role)
        {
            string baseQuery = GetBaseQuery();
            string? cardFilter = GetCardFilterForRole(role);
            string orderClause = " ORDER BY OrderedAt DESC;";

            if (cardFilter == null) return string.Empty;

            return baseQuery + cardFilter + orderClause;
        }

        public List<Orders>GetOrdersByStatusAndRole(OrderStatus orderStatus, string role)
        {
            List<Orders> orders = new List<Orders>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand command = new SqlCommand(QueryByRoleAndStatus(role), connection);
                command.Parameters.AddWithValue("@OrderStatus", orderStatus.ToString()); //convert enum to string
                command.Connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Orders order = ReadOrders(reader);
                    orders.Add(order);
                }
            }
            return orders;
        }
=======
        //get (database) connectionstring from appsettings
        _connectionString = configuration.GetConnectionString("Chapeau");
>>>>>>> Stashed changes
    }

    private Orders ReadOrders(SqlDataReader reader)
    {
        int orderID = (int)reader["OrderID"];
        int tableID = (int)reader["TableID"];
        OrderStatus status = (OrderStatus)reader["OrderStatus"];
        DateTime orderedAt = (DateTime)reader["OrderedAt"];
        string? feedback = (string)reader["Feedback"];

        return new Orders(orderID, tableID, status, orderedAt, feedback);
    }

    public List<Orders> GetAll()
    {
        List<Orders> orders = new List<Orders>();
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string query = "SELECT OrderID, TableID, OrderStatus, OrderedAt, Feedback FROM ORDERS ORDER BY OrderedAt DESC";
            SqlCommand command = new SqlCommand(query, connection);
            command.Connection.Open();
            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Orders order = ReadOrders(reader);
                orders.Add(order);
            }
        }
        return orders;
    }

    public List<Orders> GetOrdersByStatus(OrderStatus orderStatus)
    {
        List<Orders> orders = new List<Orders>();
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string query = $"SELECT OrderID, TableID, OrderStatus, OrderedAt, Feedback FROM ORDERS WHERE OrderStatus = @OrderStatus ORDER BY OrderedAt DESC"; //@parameter
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@OrderStatus", orderStatus);
            command.Connection.Open();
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

