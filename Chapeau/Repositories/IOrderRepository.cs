using Chapeau.Models;
using Microsoft.Data.SqlClient;

namespace Chapeau.Repositories
{
    public interface IOrderRepository
    {
        List<OrderModel> GetAll();

        OrderModel? GetByID(int tableId);

        void Add(OrderModel order);
        void Update(OrderModel order);
        void Delete(OrderModel order);

        bool ReadyToserve(OrderedStatus orderedStatus);

        OrderModel? ReadOrder(SqlDataReader reader);
    }
}
