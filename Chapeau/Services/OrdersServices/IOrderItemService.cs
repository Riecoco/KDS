using Chapeau.Enums;
using Chapeau.Models.OrdersModels;
namespace Chapeau.Services.OrdersServices
{
    public interface IOrderItemService
    {
        void ChangeItemStatus(OrderItem orderItem);
        void ChangeCourseStatus(OrderItem orderItem);
        void ChangeOrderStatus(OrderItem orderItem);
        void ChangeFoodCoursePrepStatus(int orderID, Category category, PrepStatus status);

    }
}
