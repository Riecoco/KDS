using Microsoft.Data.SqlClient;
using Chapeau.Models;

namespace Chapeau.Repositories.Menu
{
    public interface IServingOptions
    {
        List<ServingOptionsModel> GetAll();



        ServingOptionsModel? GetByID(int ServtypeID);

  
        ServingOptionsModel? ReadServingOption(SqlDataReader reader);
    }


}
