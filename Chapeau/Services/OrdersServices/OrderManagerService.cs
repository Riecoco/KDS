using Chapeau.Models.OrdersModels;
using Chapeau.Models;

namespace Chapeau.Services.OrdersServices
{
    //the purpose of this service is to manage the dependencies between the other existing services
    //(some methods depend on the others to work but they're in other services so cannot be used unless in a common space)
    //thus instead of putting the logic in the controller we make a new service to manage it
    public class OrderManagerService : IOrderManagerService
    {
        private readonly IOrdersService _ordersService;
        private readonly IOrderedItemService _orderedItemService;
        private readonly IMenuItemService _menuItemService;

        public OrderManagerService(IOrdersService ordersService, IOrderedItemService orderedItemService, IMenuItemService menuItemService)
        {
            _ordersService = ordersService;
            _orderedItemService = orderedItemService;
            _menuItemService = menuItemService;
        }

        //takes any list of orders and initializes it with ordered items and menu items.
        private List<Orders> PrepareOrders(List<Orders> orders, Role role)
        {
            // get the ordered items and initialise the menu items inside them
            var orderedItems = _orderedItemService.GetItemsByRole(role);
            _menuItemService.InitializeMenuItem(orderedItems);

            // group the ordered items by order id and assign them to each order in the list of orders
            var grouped = _orderedItemService.GroupOrderedItemsByOrderId(orderedItems);

            //categorize the grouped items
            CategorizeItems(orders, grouped);
            return orders;
        }

        private void CategorizeItems(List<Orders>orders, Dictionary<int, List<Models.OrdersModels.OrderedItem>> orderedItems)
        {
            foreach(var order in orders)
            {
                if (orderedItems.TryGetValue(order.OrderID, out var items))
                    foreach (var item in items)
                {
                    switch (item.MenuItem?.Category)
                    {
                        case Models.Category.Starter:
                            order.Starter?.Add(item); break;

                        case Models.Category.Entremet:
                            order.Entremet?.Add(item); break;

                        case Models.Category.Main:
                            order.Main?.Add(item); break;

                        case Models.Category.Dessert:
                            order.Dessert?.Add(item); break;

                        case Models.Category.Wines:
                        case Models.Category.Beers:
                        case Models.Category.Soft:
                        case Models.Category.Spirit:
                            order.Drinks!.Add(item); break;
                    }
                }
            }
        }

        public List<Orders> GrabRunningOrders(Role role)
        {
            var orders = _ordersService.GetRunning(role);
            return PrepareOrders(orders, role);
        }

        public List<Orders> GrabCompletedOrders(Role role)
        {
            var orders = _ordersService.GetCompleted(role);
            return PrepareOrders(orders, role);
        }
    }
}
