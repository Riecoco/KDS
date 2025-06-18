using Chapeau.Repositories.OrdersRepos;
using Chapeau.Enums;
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
            try
            {
                return _orderedItemRepo.GetById(id);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public List<Models.OrdersModels.OrderedItem> GetItemsByRole(Role role)
        {
            try
            {
                return _orderedItemRepo.GetItemsByRole(role);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new List<Models.OrdersModels.OrderedItem>();
            }
        }

        public Dictionary<int, List<Models.OrdersModels.OrderedItem>> GroupOrderedItemsByOrderId(List<Models.OrdersModels.OrderedItem> orderedItems)
        {
            try
            {
                return orderedItems.GroupBy(i => i.OrderID).ToDictionary(g => g.Key, g => g.ToList());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new Dictionary<int, List<Models.OrdersModels.OrderedItem>>();
            }
        }

            public void ChangePrepStatus(Models.OrdersModels.OrderedItem item)
            {
                try
                {
                    _orderedItemRepo.ChangePrepStatus(item);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            public void ChangeAllToPreparing(int orderID)
            {
                try
                {
                    _orderedItemRepo.ChangeAllPrepStatus(PrepStatus.Preparing, orderID);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            public void ChangeAllToReady(int orderID)
            {
                try
                {
                    _orderedItemRepo.ChangeAllPrepStatus(PrepStatus.Ready_to_serve, orderID);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            public void ChangeFoodCoursePrepStatus(int orderID, Category category, PrepStatus status)
            {
                try
                {
                    _orderedItemRepo.ChangeFoodCoursePrepStatus(orderID, category, status);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            public void MarkCategoryPreparing(int orderID, Category category)
            {
                try
                {
                    ChangeFoodCoursePrepStatus(orderID, category, PrepStatus.Preparing);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            public void MarkCategoryReady(int orderID, Category category)
            {
                try
                {
                    ChangeFoodCoursePrepStatus(orderID, category, PrepStatus.Ready_to_serve);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

    }
}
