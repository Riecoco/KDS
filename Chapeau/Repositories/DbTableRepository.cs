using Microsoft.Data.SqlClient;
using Chapeau.Models;
namespace Chapeau.Repositories
{
    public class DbTableRepository : ITableRepository
    {
        private readonly string _connectionString;

        public DbTableRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("g3project");
        }

        public List<Tables> GetAllTables()
        {
            var tables = new List<Tables>();
            using (var connection = new SqlConnection(_connectionString))
            {
                string query = @"SELECT TableID, TableNr, Status FROM TABLES";
                var command = new SqlCommand(query, connection);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tables.Add(ReadTable(reader));
                    }
                }
            }
            return tables;
        }

        public Tables GetTableById(int id)
        {
            Tables table = null;
            using (var connection = new SqlConnection(_connectionString))
            {
                string query = @"SELECT TableID, TableNr, Status FROM TABLES WHERE TableID = @TableID";
                var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@TableID", id);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        table = ReadTable(reader);
                    }
                }
            }
            return table;
        }
        private Tables ReadTable(SqlDataReader reader)
        {
            return new Tables(
                tableId: reader.GetInt32(reader.GetOrdinal("TableID")),
                tableNr: reader.GetInt32(reader.GetOrdinal("TableNr")),
                status: reader.IsDBNull(reader.GetOrdinal("Status")) ? null : reader.GetString(reader.GetOrdinal("Status"))
            );
        }

    }
}
