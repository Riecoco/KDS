using Chapeau.Models;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using System.Data;



namespace Chapeau.Repositories
{
    public class MenuItemRepositroy : IMenuItemRepository
    {
        private readonly string? _connectionString;

        public MenuItemRepositroy(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("g3project");
        }

        public MenuItemModel ReadMenuItem(SqlDataReader reader)
        {
            int itemID = (int)reader["ItemID"];
            string name = (string)reader["Name"];
            int stock = (int)reader["Stock"];
            Category category = Enum.Parse<Category>(reader["Category"].ToString());
            ServingType servingType = Enum.Parse<ServingType>(reader["ServingType"].ToString());
            decimal price = (decimal)reader["Price"];
            int isAlcoholic = (int)reader["IsAlcoholic"];


            return new MenuItemModel(itemID, name, stock, price, category, servingType, isAlcoholic);
        }

        public List<MenuItemModel> GetAll()
        {
            List<MenuItemModel> menuItems = new List<MenuItemModel>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT ItemID, Name, Stock, Category, ServingType, Price,IsAlcoholic  FROM MENU_ITEM ORDER By ItemID";
                SqlCommand command = new SqlCommand(query, connection);

                command.Connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        menuItems.Add(ReadMenuItem(reader));
                    }
                }

            }
            return menuItems;
        }

        public MenuItemModel GetById(int ItemID)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT ItemID, Name, Stock, Category, ServingType, Price, IsAlcoholic FROM MENU_ITEM WHERE ItemID = @ItemID ";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ItemID", ItemID);

                command.Connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return ReadMenuItem(reader);

                }
                else { return null; }
            }
        }

        public List<MenuItemModel> GetByCategory(Category category)
        {
            var items = new List<MenuItemModel>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetMenuItemsByCategory", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Category", (int)category);

                    connection.Open();


                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(ReadMenuItem(reader));
                        }
                    }
                }
            }
            return items;
        }
        public void Add(MenuItemModel menuItem) { }
        public void Update(MenuItemModel menuItem) { }
        public void Delecte(MenuItemModel menuItem) { }

        //Nana Yaa's code
        public Dictionary<int, List<MenuItemModel>> GroupMenuItemsById(List<MenuItemModel>menuItems)
        {
            return menuItems.GroupBy(i => i.ItemID).ToDictionary(g => g.Key, g => g.ToList());
        }

        public void AddMenuItemstoOrderedItemsByItemId(List<Models.OrdersModels.OrderedItem> orderedItems, Dictionary<int, List<MenuItemModel>> menuItems)
        {
            foreach (var orderedItem in orderedItems)
            {
                if (menuItems.TryGetValue(orderedItem.ItemID, out var items))
                    orderedItem.MenuItems = items;
            }
        }
    }
}
