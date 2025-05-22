using Microsoft.Data.SqlClient;
using Chapeau.Models;

namespace Chapeau.Repositories
{
    public interface IMenuCardItem
    {
        List<Menu_Card_Item> GetAll();

        Menu_Card_Item? GetByID(int MenuOrder);
        void Add(Menu_Card_Item menuCardItem);
        void Update(Menu_Card_Item menuCardItem);
        void Delete(Menu_Card_Item menuCardItem);

        Menu_Card_Item? ReadMenuCardItem(SqlDataReader reader);
    }
}
