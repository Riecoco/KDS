using Chapeau.Models.OrdersModels;
using Chapeau.Services;
using Chapeau.ViewModels.OrdersViewModels;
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

        private OrderedItem ReadOrderedItems(SqlDataReader reader)
        {
            int orderedItemID = (int)reader["OrderedItemID"];
            int orderID = (int)reader["OrderID"];
            int itemID = (int)reader["ItemID"];
            int quantity = (int)reader["Quantity"];
            PrepStatus status;
            Enum.TryParse(reader["PrepStatus"].ToString(), out status);
            DateTime createdAt = (DateTime)reader["CreatedAt"];
            return new OrderedItem(orderedItemID, orderID, itemID, status, createdAt, quantity);
        }        
        private OrderedItemsDisplayViewModel ReadDisplayItem(SqlDataReader reader)
        {
            string name = (string)reader["Name"];
            int quantity = (int)reader["Quantity"];
            PrepStatus status;
            Enum.TryParse(reader["PrepStatus"].ToString(), out status);

            return new OrderedItemsDisplayViewModel(name, quantity, status);
        }

        public List<OrderedItem> GetAll()
        {
            List<OrderedItem> orderedItems = new List<OrderedItem>();

            using(SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT OrderedItemID, OrderID, ItemID, CreatedAt, Quantity FROM ORDERED_ITEM";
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

        string GetBaseQuery()
        {
            return @"SELECT DISTINCT [Name], Quantity, PrepStatus FROM ORDERED_ITEM AS O 
                         JOIN MENU_ITEM AS M ON O.ItemID = M.ItemID 
                         JOIN MENU_CARD_ITEM AS MCI ON MCI.ItemID = M.ItemID ";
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

        public List<OrderedItemsDisplayViewModel>GetItemsByRole (string role)  
        {
            List<OrderedItemsDisplayViewModel> items = new List<OrderedItemsDisplayViewModel>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand command = new SqlCommand(QueryByRole(role), conn);
                command.Connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    OrderedItemsDisplayViewModel item = ReadDisplayItem(reader);
                    items.Add(item);
                }
            }
            return items;
        }
    }
}
