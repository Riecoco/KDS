using Chapeau.Models.OrdersModels;
using Microsoft.Data.SqlClient;

namespace Chapeau.Repositories
{
    public interface IOrderRepository
    {
        List<Orders> GetAll();

        Orders? GetByID(int tableId);

        void Add(Orders order);
        void Update(Orders order);
        void Delete(Orders order);

        //bool ReadyToserve(OrderedStatus orderedStatus);

        Orders? ReadOrder(SqlDataReader reader);
    }
}
