using Chapeau.Models.OrdersModels;
using Chapeau.Repositories.OrdersRepos;
using Chapeau.ViewModels.OrdersViewModels;
namespace Chapeau.Services.OrdersServices
{
    public class OrderedItemService : IOrderedItemService
    {
        private readonly IOrderedItemRepo _orderedItemRepo;
        public OrderedItemService(IOrderedItemRepo orderedItemRepo)
        {
            _orderedItemRepo = orderedItemRepo;
        }

        public List<OrderedItem> GetItemsByRole(string role)
        {
            return _orderedItemRepo.GetItemsByRole(role);
        }

        public OrderedItem? GetById(int id)
        {
            return _orderedItemRepo.GetById(id);
        }

        public void ChangePrepStatus(OrderedItem item)
        {
            _orderedItemRepo.ChangePrepStatus(item);
        }

        public Dictionary<int, List<OrderedItem>> GroupOrderedItemsByOrderId(List<OrderedItem> orderedItems)
        {
            return _orderedItemRepo.GroupOrderedItemsByOrderId(orderedItems);
        }

        public void AddOrderedItemstoOrdersByOrderId(List<Orders>orders, Dictionary<int, List<OrderedItem>>orderedItems)
        {
            _orderedItemRepo.AddOrderedItemstoOrdersByOrderId(orders, orderedItems);
        }

    }
}
