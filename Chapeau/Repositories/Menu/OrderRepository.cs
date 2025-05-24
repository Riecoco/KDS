using Chapeau.Models.OrdersModels;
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

        public Orders ReadOrder(SqlDataReader reader)
        {
            int OrderID = (int)reader["OrderID"];
            int TableId = (int)reader["TableID"];
            string FeedBack = (string)reader["Feedback"];
            DateTime OrderAt = (DateTime)reader["OrderedAt"];
            bool isCompleted = (bool)reader["IsCompleted"];
            //OrderedStatus Orderstatus = Enum.Parse<OrderedStatus>(reader["IsCompleted"].ToString());

            //return new Orders(OrderID, TableId, FeedBack, OrderAt, Orderstatus );
            return new Orders(OrderID, TableId, isCompleted, OrderAt, FeedBack);
        }


        public List<Orders> GetAll()
        {
            List<Orders> orders = new();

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

        public Orders? GetByID(int tableId)
        {
            using (SqlConnection conn = new(_connectionString))
            {
                string query = "SELECT * FROM [Order] WHERE TableID = @TableID AND IsCompleted = 'Uncomplete'";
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
                string query = @"INSERT INTO [Order] (TableID, Feedback, OrderedAt, IsCompleted)
                                 VALUES (@TableID, @Feedback, @OrderedAt, @IsCompleted)";
                SqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@TableID", order.TableID);
                cmd.Parameters.AddWithValue("@Feedback", order.Feedback ?? "");
                cmd.Parameters.AddWithValue("@OrderedAt", order.OrderedAt);
                //cmd.Parameters.AddWithValue("@IsCompleted", order.OrderSatus.ToString());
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
                                 SET TableID = @TableID, Feedback = @Feedback, OrderedAt = @OrderedAt, IsCompleted = @status 
                                 WHERE OrderID = @OrderID";
                SqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@TableID", order.TableID);
                cmd.Parameters.AddWithValue("@Feedback", order.Feedback ?? "");
                cmd.Parameters.AddWithValue("@OrderedAt", order.OrderedAt);
                //cmd.Parameters.AddWithValue("@IsCompleted", order.OrderSatus.ToString());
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

        //public bool ReadyToserve(OrderedStatus status)
        //{
        //    return status == OrderedStatus.Ready;
        //}
    }


}

