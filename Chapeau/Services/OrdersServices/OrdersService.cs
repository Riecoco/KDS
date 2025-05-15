using Chapeau.Models.OrdersModels;
using Chapeau.Repositories.OrdersRepos;

namespace Chapeau.Services.OrdersServices
{
    public class OrdersService : IOrdersService
    {
        private readonly IOrdersRepo _ordersRepo;
        public OrdersService(IOrdersRepo ordersRepo)
        {
            _ordersRepo = ordersRepo;
        }

        public List<Orders> GetAll()
        {
            return _ordersRepo.GetAll();
        }
    }
}
