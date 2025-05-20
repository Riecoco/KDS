using Chapeau.Models.OrdersModels;
using Chapeau.ViewModels.OrdersViewModels;
namespace Chapeau.Services.OrdersServices
{
    public interface IOrderedItemService
    {
        List<OrderedItem> GetAll();

        List<OrderedItemsDisplayViewModel> GetItemsByRole(string role);
    }
}
