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
            _connectionString = configuration.GetConnectionString("Chapeau");
        }

        public MenuItemModel ReadMenuItem(SqlDataReader reader)
        {
            int ItemID = (int)reader["ItemID"];
            string Name = (string)reader["Name"];
            int Stock = (int)reader["Stock"];
            Category Category = Enum.Parse<Category>(reader["Category"].ToString().Replace("/", "_or_"));
            int ServingType = (int)reader["ServingType"];
            decimal Price = (decimal)reader["Price"];
            int IsAlcoholic = (int)reader["IsAlcoholic"];


            return new MenuItemModel(Name, ItemID, Stock, Category, ServingType, Price, IsAlcoholic);
        }

        public List<MenuItemModel> GetAll()
        {
            List<MenuItemModel> menuItems = new List<MenuItemModel>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT ItemID, Name,Stock,Category,ServingType,Price,IsAlcoholic  FROM MENU_ITEM ORDER By ItemID";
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
                string query = "SELECT ItemID, Stock,Category,ServingType,Price,IsAlcoholic FROM MENU_ITEM WHERE ItemID = @ItemID ";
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
    }
}
