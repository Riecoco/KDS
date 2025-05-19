using Chapeau.Models;
using Microsoft.Data.SqlClient;

namespace Chapeau.Repositories
{
    public class MenuItemCardViewRepository : IMenuItemCardViewRepository
    {
        private readonly string? _connectionString;

        public MenuItemCardViewRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Chapeau");
        }

        public MenuItemCardViewModel? ReadMenuItemCard(SqlDataReader reader)
        {

            int ItemID = (int)reader["ItemID"];
            string Name = (string)reader["Name"];
            int Stock = (int)reader["Stock"];
            Category Category = Enum.Parse<Category>(reader["Category"].ToString().Replace("/", "_or_"));
            Serving_Type ServingType = Enum.Parse<Serving_Type>(reader["ServingType"].ToString());
            decimal Price = (decimal)reader["Price"];
            int CardID = (int)reader["CardID"];
            Cards Card = Enum.Parse<Cards>(reader["Card"].ToString());
        
            return new MenuItemCardViewModel(ItemID, Name, Stock, Category, ServingType, Price, CardID, Card);

        }

        public List<MenuItemCardViewModel> GetAll()
        {
            List<MenuItemCardViewModel> menuItemCards = new List<MenuItemCardViewModel>();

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

        public List<MenuItemCardViewModel> GetByCardID(int cardId)
        {
            List<MenuItemCardViewModel> filteredMenuItems = new List<MenuItemCardViewModel>();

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

        public List<MenuItemCardViewModel> GetByCategory(Category category)
        {
            List<MenuItemCardViewModel> filteredItems = new List<MenuItemCardViewModel>();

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

        public List<MenuItemCardViewModel> GetByCardAndCategory(int cardId, Category category)
        {
            List<MenuItemCardViewModel> filteredItems = new List<MenuItemCardViewModel>();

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

        public void Delete(MenuItemCardViewModel menuItemCard) { }
        public void Add(MenuItemCardViewModel menuItemCard) { }

        public void Update(MenuItemCardViewModel menuItemCard) { }

    }
}

