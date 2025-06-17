using Microsoft.Data.SqlClient;
using Chapeau.Models;
using Chapeau.Enums;

namespace Chapeau.Repositories.Menu
{
    public class ServingOptionsRepository : IServingOptions
    {
        private readonly string? _connectionString;

        public ServingOptionsRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("g3project");
        }

        public ServingOptionsModel? ReadServingOption(SqlDataReader reader)
        {
            int ServtypeID = (int)reader["ServtypeID"];
            Serving_Type ServingType = Enum.Parse<Serving_Type>(reader["ServingType"].ToString());
            int card = (int)reader["Card"];

            return new ServingOptionsModel(ServtypeID, ServingType, card);
        }

        public List<ServingOptionsModel> GetAll()
        {
            List<ServingOptionsModel> servingOptions = new List<ServingOptionsModel>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT ServtypeID, ServingType, Card FROM SERVING_OPTIONS";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        servingOptions.Add(ReadServingOption(reader));
                    }
                }
            }

            return servingOptions;
        }

        public ServingOptionsModel? GetByID(int ServtypeID)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT ServtypeID, ServingType, Card FROM SERVING_OPTIONS WHERE ServtypeID = @ServtypeID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ServtypeID", ServtypeID);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return ReadServingOption(reader);
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }

        public void Add(ServingOptionsModel servingOptions) { }
        public void Update(ServingOptionsModel servingOptions) { }
        public void Delete(ServingOptionsModel servingOptions) { }
    }
}
