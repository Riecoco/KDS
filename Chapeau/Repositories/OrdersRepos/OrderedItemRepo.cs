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
            _connectionString = configuration.GetConnectionString("g3project");
        }

        public OrderedItem? GetById(int id)
        {
            Console.WriteLine($"GetById called with ID: {id}");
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
            return null;
        }

        //converts object to string and then converts that into enum, if it fails nothing will be returned
        private PrepStatus ParsePrepStatus(object? value)
        {
            Enum.TryParse(value?.ToString(), out PrepStatus status);
            return status;
        }

        //Filling an OrderedItem object/instance
        private OrderedItem ReadOrderedItems(SqlDataReader reader)
        {
            int orderedItemID = (int)reader["OrderedItemID"];
            int orderID = (int)reader["OrderID"];
            int itemID = (int)reader["ItemID"];
            int quantity = (int)reader["Quantity"];
            var status = ParsePrepStatus(reader["PrepStatus"]);
            DateTime createdAt = (DateTime)reader["CreatedAt"];
            string? note = reader["Note"] == DBNull.Value ? null : (string)reader["Note"];
            return new OrderedItem(orderedItemID, orderID, itemID, quantity, status, createdAt, note);
        }

        string GetBaseQuery()
        {
            return @"SELECT OrderedItemID, OrderID, O.ItemID, Quantity, PrepStatus, CreatedAt, Note FROM ORDERED_ITEM AS O 
                         JOIN MENU_ITEM AS M ON O.ItemID = M.ItemID 
                         JOIN MENU_CARD_ITEM AS MCI ON MCI.ItemID = M.ItemID 
                            ";
        }

        string? GetCardFilterForRole(string role)
        {
            return role switch
            {
                "Bartender" => "WHERE MCI.CardID = 3;",
                "Chef" => "WHERE MCI.CardID IN(1,2);",
                _ => null
            };
        }

        // if the user is a bartender select items that only belong to CARD = "DRINKS" otherwise select the items that are lunch and dinner
        string QueryByRole(string role)
        {
            string? cardFilter = GetCardFilterForRole(role);

            if (cardFilter == null) return string.Empty;
            return GetBaseQuery() + cardFilter;
        }

        public List<OrderedItem>GetItemsByRole (string role)  
        {
            List<OrderedItem> items = new List<OrderedItem>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand command = new SqlCommand(QueryByRole(role), conn);
                command.Connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    OrderedItem item = ReadOrderedItems(reader);
                    items.Add(item);
                }
            }
            return items;
        }

        public void ChangePrepStatus(OrderedItem item)
        {
            using(SqlConnection conn = new SqlConnection(_connectionString))
            {
                try
                {
                    string query = @"UPDATE ORDERED_ITEM SET PrepStatus = @PrepStatus WHERE OrderedItemID = @OrderedItemID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@PrepStatus", item.Status.ToString());
                    cmd.Parameters.AddWithValue("@OrderedItemID", item.OrderedItemID);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
                catch(Exception ex)
                {
                    Console.WriteLine(ex);
                }
            }
        }


        public Dictionary<int, List<OrderedItem>> GroupOrderedItemsByOrderId(List<OrderedItem>orderedItems)
        {
            return orderedItems.GroupBy(i => i.OrderID).ToDictionary(g => g.Key, g => g.ToList());
        }

        public void AddOrderedItemstoOrdersByOrderId(List<Orders> orders, Dictionary<int, List<OrderedItem>> orderedItems)
        {
            foreach (var order in orders)
            {
                if (orderedItems.TryGetValue(order.OrderID, out var items))
                    order.OrderedItems = items;
            }
        }
    }
}
