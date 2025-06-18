using Microsoft.Data.SqlClient;
using Chapeau.Models;

namespace Chapeau.Repositories
{
    public interface IDrinkDetails
    {
        List<DrinkDetailsModel> GetAll();

        DrinkDetailsModel? GetByID(int itemID);

       


        DrinkDetailsModel? ReadDrinkDetail(SqlDataReader reader);
    }
}
