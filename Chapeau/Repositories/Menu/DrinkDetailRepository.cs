

using Microsoft.Data.SqlClient;
using Chapeau.Models;

namespace Chapeau.Repositories.Menu
{
    public class DrinkDetailsRepository : IDrinkDetails
    {
        private readonly string? _connectionString;

        public DrinkDetailsRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Chapeau");
        }

        public DrinkDetailsModel? ReadDrinkDetail(SqlDataReader reader)
        {
            int itemID = (int)reader["ItemID"];
            int servtypeID = (int)reader["ServtypeID"];
            int isAlcoholic = (int)reader["IsAlcoholic"];

            return new DrinkDetailsModel(itemID, servtypeID, isAlcoholic);
        }

        public List<DrinkDetailsModel> GetAll()
        {
            List<DrinkDetailsModel> drinkDetailsList = new();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT ItemID, ServtypeID, IsAlcoholic FROM DRINK_DETAILS";
                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    var drink = ReadDrinkDetail(reader);
                    if (drink != null)
                        drinkDetailsList.Add(drink);
                }
            }

            return drinkDetailsList;
        }

        public DrinkDetailsModel? GetByID(int itemID)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT ItemID, ServtypeID, IsAlcoholic FROM DRINK_DETAILS WHERE ItemID = @ItemID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ItemID", itemID);

                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return ReadDrinkDetail(reader);
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }


        public void Add(DrinkDetailsModel drinkDetails) { }

        public void Update(DrinkDetailsModel drinkDetails) { }


        public void Delete(DrinkDetailsModel drinkDetails) { }

    }
}

