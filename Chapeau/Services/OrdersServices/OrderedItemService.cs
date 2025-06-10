using Chapeau.Models.OrdersModels;
using Chapeau.Models;
using Chapeau.Repositories.OrdersRepos;
namespace Chapeau.Services.OrdersServices
{
    public class OrderedItemService : IOrderedItemService
    {
        private readonly IOrderedItemRepo _orderedItemRepo;
        public OrderedItemService(IOrderedItemRepo orderedItemRepo)
        {
            _orderedItemRepo = orderedItemRepo;
        }

        public List<Models.OrdersModels.OrderedItem> GetItemsByRole(Role role)
        {
            return _orderedItemRepo.GetItemsByRole(role);
        }

        public Models.OrdersModels.OrderedItem? GetById(int id)
        {
            return _orderedItemRepo.GetById(id);
        }

        public void ChangePrepStatus(Models.OrdersModels.OrderedItem item)
        {
            _orderedItemRepo.ChangePrepStatus(item);
        }

        public Dictionary<int, List<Models.OrdersModels.OrderedItem>> GroupOrderedItemsByOrderId(List<Models.OrdersModels.OrderedItem> orderedItems)
        {
            return _orderedItemRepo.GroupOrderedItemsByOrderId(orderedItems);
        }
    }
}
