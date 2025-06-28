using Chapeau.Enums;
using Chapeau.Models.OrdersModels;
using Chapeau.Repositories.OrdersRepos;
namespace Chapeau.Services.OrdersServices
{
    public class OrderItemService : IOrderItemService
    {
        private readonly IOrderItemRepository _orderItemRepo;
        public OrderItemService(IOrderItemRepository orderItemRepo)
        {
            _orderItemRepo = orderItemRepo;
        }

        public void ChangeItemStatus(OrderItem orderItem)
        {
            _orderItemRepo.ChangeItemStatus(orderItem);
        }

        public void ChangeCourseStatus(OrderItem orderItem)
        {
            _orderItemRepo.ChangeCourseStatus(orderItem);
        }
        public void ChangeOrderStatus(OrderItem orderItem)
        {
            _orderItemRepo.ChangeOrderStatus(orderItem);
        }

        //FERNANDO'S CODE
        public void ChangeFoodCoursePrepStatus(int orderID, Category category, PrepStatus status)
        {
            try
            {
                _orderItemRepo.ChangeFoodCoursePrepStatus(orderID, category, status);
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
