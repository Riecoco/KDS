using Chapeau.Models.OrdersModels;
namespace Chapeau.Services.OrdersServices
{
    public class OrderedItemService : IOrderedItemService
    {
        private readonly IOrderedItemService _orderedItemService;
        public OrderedItemService(IOrderedItemService orderedItemService)
        {
            _orderedItemService = orderedItemService;
        }

        public List<OrderedItem> GetAll()
        {
            return _orderedItemService.GetAll();
        }
    }
}
