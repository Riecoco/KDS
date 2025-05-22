using Chapeau.Models;

using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;

namespace Chapeau.Repositories
{
    public class MenuCardItem : IMenuCardItem
    {
        private readonly string? _connectionString;

        public MenuCardItem(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Chapeau");
        }

        public Menu_Card_Item ReadMenuCardItem(SqlDataReader reader)
        {
            int ItemID = (int)reader["ItemID"];
            int CardID = (int)reader["CardID"];
            int MenuOrder = (int)reader["MenuOrder"];
            return new Menu_Card_Item(ItemID, CardID, MenuOrder);
        }

        public List<Menu_Card_Item> GetAll()
        {
            List<Menu_Card_Item> menu_Card_Items = new List<Menu_Card_Item>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT ItemID, CardID, MenuOrder FROM MENU_CARD_ITEM ORDER BY MenuOrder";
                SqlCommand command = new SqlCommand(query, connection);

                command.Connection.Open();
                SqlDataReader reader = command.ExecuteReader();
            }
            return menu_Card_Items;

        }

        public Menu_Card_Item? GetByID(int MenuOrder)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT ItemID, CardID, MenuOrder FROM MENU_CARD_ITEM WHERE MenuOrder = @MenuOrder";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@MenuOrder", MenuOrder);

                command.Connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return ReadMenuCardItem(reader);
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }

        public void Add(Menu_Card_Item menuItem) { }
        public void Update(Menu_Card_Item menuItem) { }
        public void Delete(Menu_Card_Item menuItem) { }
    }
}
