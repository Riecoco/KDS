using Microsoft.Data.SqlClient;
using Chapeau.Models;

namespace Chapeau.Repositories
{
    public interface IMenuCardItem
    {
        List<Menu_Card_Item> GetAll();

        Menu_Card_Item? GetByID(int MenuOrder);
      

        Menu_Card_Item? ReadMenuCardItem(SqlDataReader reader);
    }
}
