using Chapeau.Models;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace Chapeau.Repositories
{
    public class DbTableRepository : ITableRepository
    {
        private readonly string _connectionString;

        public DbTableRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("g3project");
        }

        public Tables? ReadTable(SqlDataReader reader)
        {
            int tableID = (int)reader["TableID"];
            int tableNr = (int)reader["TableNr"];
            Status status;

            var statusObj = reader["Status"];
            if (statusObj == DBNull.Value || string.IsNullOrWhiteSpace(statusObj.ToString()))
            {
                status = Status.Free; // Default value
            }
            else if (!Enum.TryParse<Status>(statusObj.ToString(), out status))
            {
                status = Status.Free; // Fallback value
            }

            return new Tables(tableID, tableNr, status);
        }

        public List<Tables> GetAllTables()
        {
            List<Tables> tables = new();

            using SqlConnection conn = new(_connectionString);
            SqlCommand cmd = new("SELECT TableID, TableNr, Status FROM TABLES", conn);
            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var table = ReadTable(reader);
                if (table != null)
                    tables.Add(table);
            }
            return tables;
        }

        public Tables? GetTableById(int id)
        {
            using SqlConnection conn = new(_connectionString);
            SqlCommand cmd = new("SELECT TableID, TableNr, Status FROM TABLES WHERE TableID = @TableID", conn);
            cmd.Parameters.AddWithValue("@TableID", id);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return ReadTable(reader);
            }

            return null;
        }

        public void Update(Tables table)
        {
            using SqlConnection conn = new(_connectionString);
            SqlCommand cmd = new("UPDATE TABLES SET TableNr = @TableNr, Status = @Status WHERE TableID = @TableID", conn);
            cmd.Parameters.AddWithValue("@TableNr", table.TableNr);
            cmd.Parameters.AddWithValue("@Status", table.Status.ToString());
            cmd.Parameters.AddWithValue("@TableID", table.TableID);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Delete(Tables table)
        {
            using SqlConnection conn = new(_connectionString);
            SqlCommand cmd = new("DELETE FROM TABLES WHERE TableID = @TableID", conn);
            cmd.Parameters.AddWithValue("@TableID", table.TableID);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Add(Tables table)
        {
            using SqlConnection conn = new(_connectionString);
            SqlCommand cmd = new("INSERT INTO TABLES (TableNr, Status) VALUES (@TableNr, @Status)", conn);
            cmd.Parameters.AddWithValue("@TableNr", table.TableNr);
            cmd.Parameters.AddWithValue("@Status", table.Status.ToString());

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public bool Cansit(int currentAmountPeople)
        {
            return currentAmountPeople <= 4;
        }

        public void SetTableStatus(int tableId, Status status)
        {
            var table = GetTableById(tableId);
            if (table != null)
            {
                table.Status = status;
                Update(table);
            }
        }
    }
}