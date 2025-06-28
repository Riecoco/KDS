using Chapeau.Enums;
using Chapeau.Models.OrdersModels;

namespace Chapeau.Repositories.OrdersRepos
{
    public interface IOrderItemRepository
    {
        void ChangeItemStatus(OrderItem orderItem);
        void ChangeCourseStatus(OrderItem orderItem);
        void ChangeOrderStatus(OrderItem orderItem);
        void ChangeFoodCoursePrepStatus(int orderID, Category category, PrepStatus status);
    }
}
