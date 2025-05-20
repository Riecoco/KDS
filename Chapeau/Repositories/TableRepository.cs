using Chapeau.Models;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace Chapeau.Repositories
{
    public class TableRepository:ITable
    {
        private readonly string? _connectionString;

        public TableRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Chapeau");
        }

        public TableModel ReadTable(SqlDataReader reader)
        {
            int TableID = (int)reader["TableID"];
            int TableNr = (int)reader["TableNr"];
            Status Status = Enum.Parse<Status>(reader["Status"].ToString());

            return new TableModel(TableID, TableNr, Status);
        }

        public List<TableModel> GetAll()
        {
            List<TableModel> tables = new();

            using SqlConnection conn = new(_connectionString);
            SqlCommand cmd = new("SELECT * FROM [Table]", conn);
            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                tables.Add(ReadTable(reader));
            }
            return tables;
        }

        public TableModel? GetByID(int tableId)
        {
            using SqlConnection conn = new(_connectionString);
            SqlCommand cmd = new("SELECT * FROM [Table] WHERE TableID = @TableID", conn);
            cmd.Parameters.AddWithValue("@TableID", tableId);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return ReadTable(reader);
            }

            return null;
        }


        public void Update(TableModel table)
        {
            using SqlConnection conn = new(_connectionString);
            SqlCommand cmd = new("UPDATE [Table] SET TableNr = @TableNr, Status = @Status WHERE TableID = @TableID", conn);
            cmd.Parameters.AddWithValue("@TableNr", table.TableNr);
            cmd.Parameters.AddWithValue("@Status", table.Status.ToString());
            cmd.Parameters.AddWithValue("@TableID", table.TableID);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Delete(TableModel table) { }
        public void Add(TableModel table) { }



        public bool Cansit(int currentAmountPeople)
        {
            return currentAmountPeople <= 4;
        }
    }
}

