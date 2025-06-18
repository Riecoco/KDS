using Microsoft.Data.SqlClient;
using Chapeau.Models;


namespace Chapeau.Repositories
{
    public interface ICardRepository
    {
        List<CardModel> GetAll();

        CardModel? GetById(int CardId);

        CardModel? ReadMenuCard(SqlDataReader reader);


    }


}
