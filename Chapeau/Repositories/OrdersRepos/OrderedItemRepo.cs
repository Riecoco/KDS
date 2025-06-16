using Chapeau.Models.OrdersModels;
using Chapeau.Models;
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

        //converts object to string and then converts that into enum, if it fails nothing will be returned
        private Models.OrdersModels.PrepStatus ParsePrepStatus(object? value)
        {
            Enum.TryParse(value?.ToString(), out Models.OrdersModels.PrepStatus status);
            return status;
        }

        //Filling an OrderedItem object/instance
        private Models.OrdersModels.OrderedItem ReadOrderedItems(SqlDataReader reader)
        {
            int orderedItemID = (int)reader["OrderedItemID"];
            int orderID = (int)reader["OrderID"];
            int itemID = (int)reader["ItemID"];
            int quantity = (int)reader["Quantity"];
            var status = ParsePrepStatus(reader["PrepStatus"]);
            DateTime createdAt = (DateTime)reader["CreatedAt"];
            string? note = reader["Note"] == DBNull.Value ? null : (string)reader["Note"];
            return new Models.OrdersModels.OrderedItem(orderedItemID, orderID, itemID, quantity, status, createdAt, note);
        }

        public Models.OrdersModels.OrderedItem? GetById(int id)
        {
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

        string GetBaseQuery()
        {
            return @"SELECT OrderedItemID, OrderID, O.ItemID, Quantity, PrepStatus, CreatedAt, Note FROM ORDERED_ITEM AS O 
                         JOIN MENU_ITEM AS M ON O.ItemID = M.ItemID 
                         JOIN MENU_CARD_ITEM AS MCI ON MCI.ItemID = M.ItemID 
                            ";
        }

        // if the user is a bartender select items that only belong to CARD = "DRINKS" otherwise select the items that are lunch and dinner
        string? GetCardFilterForRole(Role role)
        {
            return role switch
            {
                Role.Bartender => "WHERE MCI.CardID = 3;",
                _ => "WHERE MCI.CardID IN(1,2);"
            };
        }

        string QueryByRole(Role role)
        {
            string? cardFilter = GetCardFilterForRole(role);

            if (cardFilter == null) return string.Empty;
            return GetBaseQuery() + cardFilter;
        }

        public List<Models.OrdersModels.OrderedItem> GetItemsByRole(Role role)
        {
            List<Models.OrdersModels.OrderedItem> items = new List<Models.OrdersModels.OrderedItem>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand command = new SqlCommand(QueryByRole(role), conn);
                command.Connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Models.OrdersModels.OrderedItem item = ReadOrderedItems(reader);
                    items.Add(item);
                }
            }
            return items;
        }

        public Dictionary<int, List<Models.OrdersModels.OrderedItem>> GroupOrderedItemsByOrderId(List<Models.OrdersModels.OrderedItem> orderedItems)
        {
            return orderedItems.GroupBy(i => i.OrderID).ToDictionary(g => g.Key, g => g.ToList());
        }

        public void ChangePrepStatus(Models.OrdersModels.OrderedItem item)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE ORDERED_ITEM SET PrepStatus = @PrepStatus WHERE OrderedItemID = @OrderedItemID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PrepStatus", item.Status.ToString());
                cmd.Parameters.AddWithValue("@OrderedItemID", item.OrderedItemID);
                cmd.Connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void ChangeAllPrepStatus(PrepStatus status, int orderID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE ORDERED_ITEM SET PrepStatus = @PrepStatus WHERE OrderID = @OrderID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PrepStatus", status.ToString());
                cmd.Parameters.AddWithValue("@OrderID", orderID);
                cmd.Connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void ChangeFoodCoursePrepStatus(int orderID, Category category, PrepStatus status)
        {
            using(SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE O
                                 SET O.PrepStatus = @Status
                                 FROM ORDERED_ITEM AS O
                                 JOIN MENU_ITEM AS M ON O.ItemID = M.ItemID
                                 WHERE O.OrderID = @OrderID 
                                 AND M.Category = @category";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Connection.Open();
                cmd.Parameters.AddWithValue("@Category", category.ToString());
                cmd.Parameters.AddWithValue("@OrderID", orderID.ToString());
                cmd.Parameters.AddWithValue("@Status", status.ToString());
                cmd.ExecuteNonQuery();
            }
        }
    }
}
