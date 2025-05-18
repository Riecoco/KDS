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

        public void CreateTable(Tables table)
        {
            _tableRepository.CreateTable(table);
        }

        public void UpdateTable(Tables table)
        {
            _tableRepository.UpdateTable(table);
        }

        public void DeleteTable(int id)
        {
            _tableRepository.DeleteTable(id);
        }

        public void OpenTable(Tables table)
        {
            _tableRepository.OpenTable(table);
        }

        public void CloseTable(Tables table)
        {
            _tableRepository.CloseTable(table);
        }
    }
}
