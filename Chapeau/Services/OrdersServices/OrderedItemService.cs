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

        public Models.OrdersModels.OrderedItem? GetById(int id)
        {
            return _orderedItemRepo.GetById(id);
        }

        public List<Models.OrdersModels.OrderedItem> GetItemsByRole(Role role)
        {
            return _orderedItemRepo.GetItemsByRole(role);
        }

        public Dictionary<int, List<Models.OrdersModels.OrderedItem>> GroupOrderedItemsByOrderId(List<Models.OrdersModels.OrderedItem> orderedItems)
        {
            return orderedItems.GroupBy(i => i.OrderID).ToDictionary(g => g.Key, g => g.ToList());
        }

        public void ChangePrepStatus(Models.OrdersModels.OrderedItem item)
        {
            _orderedItemRepo.ChangePrepStatus(item);
        }

        public void ChangeAllToPreparing(int orderID)
        {
            _orderedItemRepo.ChangeAllPrepStatus(PrepStatus.Preparing, orderID);
        }

        public void ChangeAllToReady(int orderID)
        {
            _orderedItemRepo.ChangeAllPrepStatus(PrepStatus.Ready_to_serve, orderID);
        }

        public void ChangeFoodCoursePrepStatus(int orderID, Category category, PrepStatus status)
        {
            _orderedItemRepo.ChangeFoodCoursePrepStatus(orderID, category, status);
        }
        public void MarkCategoryPreparing(int orderID, Category category)
        {
            ChangeFoodCoursePrepStatus(orderID, category, PrepStatus.Preparing);
        }

        public void MarkCategoryReady(int orderID, Category category)
        {
            ChangeFoodCoursePrepStatus(orderID, category, PrepStatus.Ready_to_serve);
        }

    }
}
