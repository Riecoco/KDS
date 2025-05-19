using Chapeau.Models;
using Microsoft.Data.SqlClient;

namespace Chapeau.Repositories
{
    public interface ITable
    {
        List<TableModel> GetAll();

        TableModel? GetByID(int tableId);

        void Add(TableModel table);
        void Update(TableModel table);
        void Delete(TableModel table);

        bool Cansit(int CurrentAmountPeople);
        TableModel? ReadTable(SqlDataReader reader);
    }
}
