using Chapeau.Repositories.Orders;

namespace Chapeau.Services.Orders
{
    public class OrdersService : IOrdersService
    {
        private readonly IOrdersRepo _ordersRepo;
        public OrdersService(IOrdersRepo ordersRepo)
        {
            _ordersRepo = ordersRepo;
        }
    }
}
