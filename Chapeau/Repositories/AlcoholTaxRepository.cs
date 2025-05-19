using Chapeau.Models;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;

namespace Chapeau.Repositories
{
    public class AlcoholTaxRepository:IAlcoholTax
    {

        private readonly string? _connectionString;

        public AlcoholTaxRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Chapeau");
        }

        public AlcoholTaxModel ReadAlcoholTax(SqlDataReader reader)
        {
            int IsAlcoholic = (int)reader["IsAlcoholic"];
            decimal VatRate = (decimal)reader["VATRate"];
            return new AlcoholTaxModel(IsAlcoholic, VatRate);
        }

        public List<AlcoholTaxModel> GetAll()
        {
            List<AlcoholTaxModel> alcoholTax = new List<AlcoholTaxModel>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT IsAlcoholic, VATRate, MenuOrder FROM ALCOHOL_TAX ORDER BY IsAlcoholic";
                SqlCommand command = new SqlCommand(query, connection);

                command.Connection.Open();
                SqlDataReader reader = command.ExecuteReader();
            }
            return alcoholTax;
        }

        public AlcoholTaxModel? GetByID( int IsAlcoholic)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT IsAlcoholic, VATRate FROM ALCOHOL_TAX WHERE IsAlcoholic = @IsAlcoholic";
                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@IsAlcoholic",IsAlcoholic);

                command.Connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return ReadAlcoholTax(reader);
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }

        public void Add(AlcoholTaxModel alcoholTax) { }
        public void Update(AlcoholTaxModel alcoholTax) { }
        public void Delete(AlcoholTaxModel alcoholTax) { }
    }
}
