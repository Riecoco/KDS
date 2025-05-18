using Chapeau.Models;
using System.Collections.Generic;

namespace Chapeau.Repositories
{
    public interface ITableRepository
    {
        List<Tables> GetAllTables();
        Tables GetTableById(int id);
        void CreateTable(Tables table);
        void UpdateTable(Tables table);
        void DeleteTable(int id);
        void OpenTable(Tables table);
        void CloseTable(Tables table);
    }
}
