using Chapeau.Models.OrdersModels;
using Microsoft.Data.SqlClient;

namespace Chapeau.Repositories.OrdersRepos
{
    public class OrderedItemRepo : IOrderedItemRepo
    {
        private readonly string? _connectionString;
        public OrderedItemRepo(IConfiguration configuration)
        {
            //get (database) connectionstring from appsettings
            _connectionString = configuration.GetConnectionString("Chapeau");
        }

        private OrderedItem ReadOrderedItems(SqlDataReader reader)
        {
            int orderedItemID = (int)reader["OrderedItemID"];
            int orderID = (int)reader["OrderID"];
            int itemID = (int)reader["ItemID"];
            int quantity = (int)reader["Quantity"];
            DateTime createdAt = (DateTime)reader["CreatedAt"];
            return new OrderedItem(orderedItemID, orderID, itemID, createdAt, quantity);
        }

        public List<OrderedItem> GetAll()
        {
            List<OrderedItem> orderedItems = new List<OrderedItem>();

            using(SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT OrderItemID, OrderID, ItemID, CreatedAt, Quantity FROM ORDERED_ITEM";
                SqlCommand command = new SqlCommand(query, conn);
                command.Connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    OrderedItem order = ReadOrderedItems(reader);
                    orderedItems.Add(order);
                }
            }
            return orderedItems;
        }
    }
}
