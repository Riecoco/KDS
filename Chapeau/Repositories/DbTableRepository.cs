using Chapeau.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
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

        // Helper method to create database connection
        private SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public Tables? ReadTable(SqlDataReader reader)
        {
            try
            {
                int tableID = (int)reader["TableID"];
                int tableNr = (int)reader["TableNr"];
                Status status = Status.Free; // Default value

                var statusObj = reader["Status"];
                if (statusObj != DBNull.Value && !string.IsNullOrWhiteSpace(statusObj.ToString()))
                {
                    Enum.TryParse<Status>(statusObj.ToString(), out status);
                }

                return new Tables(tableID, tableNr, status);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public List<Tables> GetAllTables()
        {
            List<Tables> tables = new();

            try
            {
                using SqlConnection conn = CreateConnection();
                SqlCommand cmd = new("SELECT TableID, TableNr, Status FROM TABLES", conn);

                conn.Open();
                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var table = ReadTable(reader);
                    if (table != null)
                        tables.Add(table);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving tables: {ex.Message}", ex);
            }

            return tables;
        }

        public Tables? GetTableById(int id)
        {
            try
            {
                using SqlConnection conn = CreateConnection();
                SqlCommand cmd = new("SELECT TableID, TableNr, Status FROM TABLES WHERE TableID = @TableID", conn);
                cmd.Parameters.AddWithValue("@TableID", id);

                conn.Open();
                using SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return ReadTable(reader);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving table with ID {id}: {ex.Message}", ex);
            }

            return null;
        }

        public void Update(Tables table)
        {
            try
            {
                using SqlConnection conn = CreateConnection();
                SqlCommand cmd = new("UPDATE TABLES SET TableNr = @TableNr, Status = @Status WHERE TableID = @TableID", conn);
                cmd.Parameters.AddWithValue("@TableNr", table.TableNr);
                cmd.Parameters.AddWithValue("@Status", table.Status.ToString());
                cmd.Parameters.AddWithValue("@TableID", table.TableID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating table with ID {table.TableID}: {ex.Message}", ex);
            }
        }

        public void Delete(Tables table)
        {
            try
            {
                using SqlConnection conn = CreateConnection();
                SqlCommand cmd = new("DELETE FROM TABLES WHERE TableID = @TableID", conn);
                cmd.Parameters.AddWithValue("@TableID", table.TableID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting table with ID {table.TableID}: {ex.Message}", ex);
            }
        }

        public void Add(Tables table)
        {
            try
            {
                using SqlConnection conn = CreateConnection();
                SqlCommand cmd = new("INSERT INTO TABLES (TableNr, Status) VALUES (@TableNr, @Status)", conn);
                cmd.Parameters.AddWithValue("@TableNr", table.TableNr);
                cmd.Parameters.AddWithValue("@Status", table.Status.ToString());

                conn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding table: {ex.Message}", ex);
            }
        }
        public void SetTableStatus(int tableId, Status status)
        {
            try
            {
                var table = GetTableById(tableId);
                if (table != null)
                {
                    table.Status = status;
                    Update(table);
                }
                else
                {
                    throw new KeyNotFoundException($"Table with ID {tableId} not found");
                }
            }
            catch (KeyNotFoundException)
            {
                throw; // Pass through the specific exception
            }
            catch (Exception ex)
            {
                throw new Exception($"Error setting table status for table ID {tableId}: {ex.Message}", ex);
            }
        }
    }
}