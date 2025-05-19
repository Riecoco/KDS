using Chapeau.Models;
using Microsoft.Data.SqlClient;

namespace Chapeau.Repositories
{
    public interface IOrderedItem
    {

        List<OrderedItem> GetAll();

        OrderedItem? GetByID(int tableId);

        void Add(OrderedItem orderitem);
        void Update(OrderedItem orderitem);
        void Delete(OrderedItem orderitem);

        bool CanServe(int Stock, int quantity);

        int UpdateStock(int itemId, int Quantity);

        OrderedItem? ReadOrderItem(SqlDataReader reader);
    }
}
