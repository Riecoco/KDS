using Chapeau.Models.OrdersModels;
using Chapeau.ViewModels.OrdersViewModels;
namespace Chapeau.Repositories.OrdersRepos
{
    public interface IOrderedItemRepo
    {
        List<OrderedItem> GetAll();
        List<OrderedItemsDisplayViewModel> GetItemsByRole(string role);

    }
}
