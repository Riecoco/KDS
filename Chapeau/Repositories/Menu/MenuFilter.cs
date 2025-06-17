using Chapeau.Enums;
using Chapeau.Models;
using Microsoft.Data.SqlClient;

namespace Chapeau.Repositories
{
    public class MenuFilter : IMenuFilterRepository
    {
        private readonly string? _connectionString;

        public MenuFilter(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("g3project");
        }

        public MenuFilterModel? ReadMenuItemCard(SqlDataReader reader)
        {

            int ItemID = (int)reader["ItemID"];
            string Name = (string)reader["Name"];
            int Stock = (int)reader["Stock"];
            Category Category = Enum.Parse<Category>(reader["Category"].ToString());
            Serving_Type ServingType = Enum.Parse<Serving_Type>(reader["ServingType"].ToString());
            decimal Price = (decimal)reader["Price"];
            int CardID = (int)reader["CardID"];
            Cards Card = Enum.Parse<Cards>(reader["Card"].ToString());
        
            return new MenuFilterModel(ItemID, Name, Stock, Category, ServingType, Price, CardID, Card);

        }

        public List<MenuFilterModel> GetAll()
        {
            List<MenuFilterModel> menuItemCards = new List<MenuFilterModel>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM VIEW_MENU_ITEM_CARD";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        menuItemCards.Add(ReadMenuItemCard(reader));
                    }
                }
            }

            return menuItemCards;
        }

        public List<MenuFilterModel> GetByCardID(int cardId)
        {
            List<MenuFilterModel> filteredMenuItems = new List<MenuFilterModel>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM VIEW_MENU_ITEM_CARD WHERE CardID = @CardID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@CardID", cardId);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        filteredMenuItems.Add(ReadMenuItemCard(reader));
                    }
                }
            }

            return filteredMenuItems;
        }

        public List<MenuFilterModel> GetByCategory(Category category)
        {
            List<MenuFilterModel> filteredItems = new List<MenuFilterModel>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM VIEW_MENU_ITEM_CARD WHERE Category = @Category";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Category",  category.ToString());

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        filteredItems.Add(ReadMenuItemCard(reader));
                    }
                }
            }

            return filteredItems;
        }

        public List<MenuFilterModel> GetByCardAndCategory(int cardId, Category category)
        {
            List<MenuFilterModel> filteredItems = new List<MenuFilterModel>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM VIEW_MENU_ITEM_CARD WHERE CardID = @CardID AND Category = @Category";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@CardID", cardId);
                command.Parameters.AddWithValue("@Category", category.ToString());

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        filteredItems.Add(ReadMenuItemCard(reader));
                    }
                }
            }

            return filteredItems;
        }

        public void Delete(MenuFilterModel menuItemCard) { }
        public void Add(MenuFilterModel menuItemCard) { }

        public void Update(MenuFilterModel menuItemCard) { }

    }
}

