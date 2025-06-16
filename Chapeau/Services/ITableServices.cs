using System.Collections.Generic;
using Chapeau.Models;

public interface ITableServices
{
    List<Tables> GetAllTables();
    Tables GetTableById(int id);
    void SetTableStatus(int tableId, Status status);
    void EnsureTableOccupied(int tableId);  //Ensures the table is occupied, throws if not. Working for set occupied when detecting orders
}
