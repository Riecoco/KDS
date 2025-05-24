using Microsoft.Data.SqlClient;
using Chapeau.Models;

namespace Chapeau.Repositories
{
    public interface IDrinkDetails
    {
        List<DrinkDetailsModel> GetAll();

        DrinkDetailsModel? GetByID(int itemID);

        void Add(DrinkDetailsModel drinkDetails);
        void Update(DrinkDetailsModel drinkDetails);
        void Delete(DrinkDetailsModel drinkDetails);


        DrinkDetailsModel? ReadDrinkDetail(SqlDataReader reader);
    }
}
