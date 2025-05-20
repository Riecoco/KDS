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
            _connectionString = configuration.GetConnectionString("Chapeau");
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

        public List<Orders>GetOrdersByStatus(OrderStatus orderStatus)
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
    }
}
