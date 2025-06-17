using Microsoft.Data.SqlClient;
using Chapeau.Models;

namespace Chapeau.Repositories.Menu
{
    public interface IServingOptions
    {
        List<ServingOptionsModel> GetAll();



        ServingOptionsModel? GetByID(int ServtypeID);

        void Add(ServingOptionsModel servingOptions);
        void Update(ServingOptionsModel servingOptions);
        void Delete(ServingOptionsModel servingOptions);
        ServingOptionsModel? ReadServingOption(SqlDataReader reader);
    }


}
