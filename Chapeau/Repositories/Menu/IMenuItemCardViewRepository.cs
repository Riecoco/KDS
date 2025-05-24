using Chapeau.Models;
using Microsoft.Data.SqlClient;

namespace Chapeau.Repositories
{

    public interface IMenuItemCardViewRepository
    {
        List<MenuItemCardViewModel> GetAll();
        List<MenuItemCardViewModel> GetByCardID(int cardId);
        List<MenuItemCardViewModel> GetByCategory(Category category);
        List<MenuItemCardViewModel> GetByCardAndCategory(int cardId, Category category);


        void Delete(MenuItemCardViewModel menuItemCard);
        void Add(MenuItemCardViewModel menuItemCard);

        void Update(MenuItemCardViewModel menuItemCard);

        MenuItemCardViewModel? ReadMenuItemCard(SqlDataReader reader);
    }


}
