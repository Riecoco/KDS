using Chapeau.Models;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using Chapeau.Enums;

namespace Chapeau.Repositories
{
    public class CardRepository : ICardRepository
    {
        private readonly string? _connectionString;

        public CardRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Chapeau");
        }

        public CardModel ReadMenuCard(SqlDataReader reader)
        {
            int CardId = (int)reader["CardID"];
            Cards Card = (Cards)(int)reader["Card"];
            return new CardModel(CardId, Card);
        }

        public List<CardModel> GetAll()
        {
            List<CardModel> menuCards = new List<CardModel>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT CardID, Card FROM CARD ORDER By Card";
                SqlCommand command = new SqlCommand(query, connection);

                command.Connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        menuCards.Add(ReadMenuCard(reader));
                    }
                }


            }
            return menuCards;
        }

        public CardModel GetById(int CardId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT CardID,Card FROM CARD WHERE CardID = @CARDID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@CardID", CardId);

                command.Connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return ReadMenuCard(reader);

                }
                else { return null; }

            }
        }

        public void Add(CardModel menuCard) { }
        public void Update(CardModel menuCard) { }
        public void Delete(CardModel menuCard) { }

    }
}
