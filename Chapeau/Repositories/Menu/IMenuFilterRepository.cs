using Chapeau.Enums;
using Chapeau.Models;
using Microsoft.Data.SqlClient;

namespace Chapeau.Repositories
{

    public interface IMenuFilterRepository
    {
        List<MenuFilterModel> GetAll();
        List<MenuFilterModel> GetByCardID(int cardId);
        List<MenuFilterModel> GetByCategory(Category category);
        List<MenuFilterModel> GetByCardAndCategory(int cardId, Category category);

        MenuFilterModel? ReadMenuItemCard(SqlDataReader reader);
    }


}
