using Chapeau.Models;
using Chapeau.Models.OrdersModels;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using Chapeau.Enums;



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
            Serving_Type servingType = Enum.Parse<Serving_Type>(reader["ServingType"].ToString());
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

        public void ReduceStockAfterOrder(Orders orders)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
                UPDATE MENU_ITEM
                SET Stock = Stock - oi.Quantity
                FROM MENU_ITEM m
                INNER JOIN ORDERED_ITEM oi ON m.ItemID = oi.ItemID
                WHERE oi.OrderID = @OrderID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderID", orders.OrderID);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }


        //Nana Yaa's code
        public void InitializeMenuItem (List<Models.OrdersModels.OrderedItem> orderedItems)
        {
            List<MenuItemModel> menuItems = GetAll();

            //converts list to dictionary where the key is the id and the value is the MenuItemModel object
            var menuItemDict = menuItems.ToDictionary(mi => mi.ItemID);

            //for each of the ordered items in the list look inside the dictionary to find the corresponding MenuItemModel,
            //when it finds it it sets the MenuItem property as that object found in the dictionary
            foreach (var orderItem in orderedItems)
            {
                if (menuItemDict.TryGetValue(orderItem.ItemID, out var menuItem))
                {
                    orderItem.MenuItem = menuItem;
                }
            }
        }
    }
}
