using Chapeau.Models.OrdersModels;
namespace Chapeau.Services.OrdersServices
{
    public interface IOrderedItemService
    {
        List<OrderedItem> GetAll();
    }
}
