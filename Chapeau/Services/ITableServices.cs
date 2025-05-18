using System.Collections.Generic;
using Chapeau.Models;

public interface ITableServices
{
    List<Tables> GetAllTables();
    Tables GetTableById(int id);
    void CreateTable(Tables table);
    void UpdateTable(Tables table);
    void DeleteTable(int id);
    void OpenTable(Tables table);
    void CloseTable(Tables table);
}
