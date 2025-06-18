using Chapeau.Enums;
using Chapeau.Models;
using Chapeau.ViewModels;
using System;
using System.Collections.Generic;

public interface ITableServices
{
    List<Tables> GetAllTables();
    Tables GetTableById(int id);
    void SetTableStatus(int tableId, Status status);
    void EnsureTableOccupied(int tableId);
    bool UpdateTableStatusBasedOnOrders(int tableId);
    bool CanTableBeFreed(int tableId);
    void MarkOrderAsServed(int tableId);
    string DetermineTableOrderStatus(int tableId, TableOrderStatus orderStatus);
    ManageTablesViewModel PrepareManageTablesViewModel(List<int> unavailableIds);
    bool CanChangeTableStatus(int tableId, Status status);

}