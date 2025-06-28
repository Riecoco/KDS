using Chapeau.Models;
using Chapeau.Models.OrdersModels;
using Chapeau.Repositories.OrdersRepos;

namespace Chapeau.Services.OrdersServices
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;

        public OrderService(IOrderRepository orderRepo)
        {
            _orderRepo = orderRepo;
        }
        //Nana Yaa's methods
        public List<Order> GetRunningOrders(User user)
        {
            return GetOrdersByRoleAndStatus(user, false);
        }

        public List<Order> GetCompletedOrders(User user)
        {
            return GetOrdersByRoleAndStatus(user, true);
        }

        public void CompleteOrRecallAnOrder(Order order)
        {
            _orderRepo.CompleteOrRecallAnOrder(order);
        }

        //Helper Method
        private List<Order> GetOrdersByRoleAndStatus(User user, bool isCompleted) //true = completed, false = running
        {
            int[] cardIds = user.Role == Enums.Role.Bartender ? new[] { 3 } : new[] { 1, 2 }; //if bartender, cardid 3(drinks) else lucnch/dinner (1,2)
            return _orderRepo.GetOrdersByCard(cardIds)
                .Where(order => order.IsCompleted == isCompleted)
                .ToList(); //linq queries are ienummerable so I have to change to list
        }
        
        //Hanieh's methods
        public Order? GetOrderWithDetails(int tableId)
        {
            return _orderRepo.GetOrderWithDetails(tableId);
        }
        public bool IsValidOrder(Order? order)
        {
            return order != null && order.Items != null && order.Items.Any();
        }

    }
}
