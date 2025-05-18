using Chapeau.Models;
using System.Collections.Generic;

namespace Chapeau.Repositories
{
    public interface ITableRepository
    {
        List<Tables> GetAllTables();
        Tables GetTableById(int id);
    }
}
