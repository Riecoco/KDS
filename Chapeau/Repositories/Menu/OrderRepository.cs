using Chapeau.Models;
using Microsoft.Data.SqlClient;

namespace Chapeau.Repositories
{
    public class OrderRepository: IOrderRepository
    {
        private readonly string? _connectionString;

        public OrderRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("g3project");
        }

        public OrderModel ReadOrder(SqlDataReader reader)
        {
            int OrderID = (int)reader["OrderID"];
            int TableId = (int)reader["TableID"];
            string FeedBack = (string)reader["Feedback"];
            DateTime OrderAt = (DateTime)reader["OrderedAt"];
            OrderedStatus Orderstatus = Enum.Parse<OrderedStatus>(reader["OrderStatus"].ToString());

            return new OrderModel(OrderID, TableId, FeedBack, OrderAt, Orderstatus );
        }


        public List<OrderModel> GetAll()
        {
            List<OrderModel> orders = new();

            using (SqlConnection conn = new(_connectionString))
            {
                string query = "SELECT * FROM [Order]";
                SqlCommand cmd = new(query, conn);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(ReadOrder(reader));
                    }
                }
            }

            return orders;
        }

        public OrderModel? GetByID(int tableId)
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
                        return ReadOrder(reader);
                    }
                }
            }

            return null;
        }

        public void Add(OrderModel order)
        {
            using (SqlConnection conn = new(_connectionString))
            {
                string query = @"INSERT INTO [Order] (TableID, Feedback, OrderedAt, OrderStatus)
                                 VALUES (@TableID, @Feedback, @OrderedAt, @OrderStatus)";
                SqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@TableID", order.TableID);
                cmd.Parameters.AddWithValue("@Feedback", order.Feedback ?? "");
                cmd.Parameters.AddWithValue("@OrderedAt", order.OrderedAt);
                cmd.Parameters.AddWithValue("@OrderStatus", order.OrderSatus.ToString());

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(OrderModel order)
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
                cmd.Parameters.AddWithValue("@OrderStatus", order.OrderSatus.ToString());
                cmd.Parameters.AddWithValue("@OrderID", order.OrderID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(OrderModel order)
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

        public bool ReadyToserve(OrderedStatus status)
        {
            return status == OrderedStatus.Ready;
        }
    }


}

