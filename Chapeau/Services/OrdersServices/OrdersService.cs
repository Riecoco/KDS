using Chapeau.Enums;
using Chapeau.Models.OrdersModels;
using Chapeau.Repositories.OrdersRepos;
using Chapeau.ViewModels;

namespace Chapeau.Services.OrdersServices
{
    public class OrdersService : IOrdersService
    {
        private readonly IOrdersRepo _ordersRepo;
        private readonly ITableServices _tableServices;

        public OrdersService(IOrdersRepo ordersRepo, ITableServices tableServices) // Inject ITableServices
        {
            _ordersRepo = ordersRepo;
            _tableServices = tableServices;
        }

        public Orders? GetByID(int tableId)
        {
            return _ordersRepo.GetByID(tableId);
        }
        //Hanieh's methods
        // public OrderSummary GetOrderSummary(int tableId)
        // {
        //     return _ordersRepo.GetOrderSummary(tableId);
        // }
        
         //checks if the order is valid and has items
        // public bool IsValidOrder(OrderSummary? summary)
        // {
        //     return summary != null && summary.Items != null && summary.Items.Any();
        // }
        
        // Fernando's method for drink and food status test
        public TableOrderStatus GetTableOrderStatus(int tableId)
        {
            return _ordersRepo.GetTableOrderStatus(tableId);
        }
    }
}
