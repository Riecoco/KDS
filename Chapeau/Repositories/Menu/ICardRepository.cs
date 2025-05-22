using Microsoft.Data.SqlClient;
using Chapeau.Models;


namespace Chapeau.Repositories
{
    public interface ICardRepository
    {
        List<CardModel> GetAll();

        CardModel? GetById(int CardId);

        void Add(CardModel menuCard);
        void Update(CardModel menuCard);
        void Delete(CardModel menuCard);

        CardModel? ReadMenuCard(SqlDataReader reader);


    }


}
