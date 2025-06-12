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

        private void CategorizeItems(List<Orders> orders, Dictionary<int, List<OrderedItem>> orderedItems)
        {
            foreach (var order in orders)
            {
                //check for any ordered items in the list for the particular order if there are store them in items then...
                if (orderedItems.TryGetValue(order.OrderID, out var items))
                {
                    foreach (var item in items)
                    {
                        var category = item.MenuItem?.Category; //get the category of the menu item
                        if (category == null) //skip the item if the category doesn't exist
                            continue;

                        if (!order.CategorizedItems.ContainsKey(category.Value)) //if the dictionary doesn't already have this category as a key
                        {
                            order.CategorizedItems[category.Value] = new List<OrderedItem>(); //make a new list of ordered items for that category; .Value used because menuitem is nullable
                        }

                        order.CategorizedItems[category.Value].Add(item); //add the item to the category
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
