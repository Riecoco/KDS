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

        public List<OrderedItem> GetAll()
        {
            return _orderedItemRepo.GetAll();
        }

        public List<OrderedItemsDisplayViewModel> GetItemsByRole(string role)
        {
            return _orderedItemRepo.GetItemsByRole(role);
        }
    }
}
