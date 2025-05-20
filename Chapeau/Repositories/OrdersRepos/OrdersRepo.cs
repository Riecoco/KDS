using Chapeau.Models.OrdersModels;
using Microsoft.Data.SqlClient;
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
        string QueryByRoleAndStatus(string role)
        {
            //select and join as one string
            string q = @"SELECT DISTINCT O.OrderID, O.TableID, O.OrderStatus, O.OrderedAt, O.Feedback 
                         FROM ORDERS AS O 
                         JOIN ORDERED_ITEM AS OI ON O.OrderID = OI.OrderID
                         JOIN MENU_ITEM AS M ON OI.ItemID = M.ItemID
                         JOIN MENU_CARD_ITEM AS MCI ON M.ItemID = MCI.ItemID
                         WHERE OrderStatus = @OrderStatus AND ";
            string o = "ORDER BY OrderedAt DESC;";
            string query;

            //the query + the card = drinks or lunch/dinner conditions (concatenation)
            if (role == "Bartender")
            {
                query = q + "MCI.CardID = 3" + o;
            }
            else
            {
                query = q + "MCI.CardID IN(1,2)" + o;
            }
            return query;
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
    }
}
