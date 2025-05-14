namespace Chapeau.Services.Orders
{
    public class OrderedItemService : IOrderedItemService
    {
        private readonly IOrderedItemService _orderedItemService;
        public OrderedItemService(IOrderedItemService orderedItemService)
        {
            _orderedItemService = orderedItemService;
        }
    }
}
