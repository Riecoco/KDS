using Microsoft.Data.SqlClient;
using Chapeau.Models;


namespace Chapeau.Repositories
{
    public interface IAlcoholTax
    {
        List<AlcoholTaxModel> GetAll();
        AlcoholTaxModel? GetByID(int IsAlcoholic);

        void Add(AlcoholTaxModel alcoholTax);
        void Update(AlcoholTaxModel alcoholTax);
        void Delete(AlcoholTaxModel alcoholTax);
        AlcoholTaxModel? ReadAlcoholTax(SqlDataReader reader);
    }
    
}
