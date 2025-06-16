using Chapeau.Repositories;
using Chapeau.Models;
using Chapeau.Repositories;
using System.Collections.Generic;

namespace Chapeau.Services
{
    public class TableServices : ITableServices
    {
        private readonly ITableRepository _tableRepository;

        public TableServices(ITableRepository tableRepository)
        {
            _tableRepository = tableRepository;
        }

        public List<Tables> GetAllTables()
        {
            return _tableRepository.GetAllTables();
        }

        public Tables GetTableById(int id)
        {
            return _tableRepository.GetTableById(id);
        }

        public void SetTableStatus(int tableId, Status status)
        {
            _tableRepository.SetTableStatus(tableId, status);
        }
        public void EnsureTableOccupied(int tableId) //Ensures the table is occupied, throws if not. Working for set occupied when detecting orders
        {
            var table = GetTableById(tableId);
            if (table.Status != Status.Occupied)
            {
                SetTableStatus(tableId, Status.Occupied);
            }
        }
    }
}
