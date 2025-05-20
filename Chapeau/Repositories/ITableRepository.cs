using Chapeau.Models;
using Microsoft.Data.SqlClient;

namespace Chapeau.Repositories
{
    public interface ITableRepository
    {
        List<Tables> GetAllTables();
        Tables? GetTableById(int id);

        void Add(Tables table);
        void Update(Tables table);
        void Delete(Tables table);

        bool Cansit(int currentAmountPeople);
        Tables? ReadTable(SqlDataReader reader);

        void SetTableStatus(int tableId, Status status);
    }
}