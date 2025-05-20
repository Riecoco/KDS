using System.Collections.Generic;
using Chapeau.Models;

public interface ITableServices
{
    List<Tables> GetAllTables();
    Tables GetTableById(int id);
    void SetTableStatus(int tableId, Status status);
}
