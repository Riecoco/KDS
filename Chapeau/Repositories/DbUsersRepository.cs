using Microsoft.Data.SqlClient;
using Chapeau.Models;
using System;
using System.Collections.Generic;
using Chapeau.Enums;

namespace Chapeau.Repositories
{
    public class DbUsersRepository : IUsersRepository
    {
        private readonly string _connectionString;

        public DbUsersRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("g3project");
        }

        // Helper method for creating connection
        private SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        private Role ParseRole(object? value)
        {
            if (Enum.TryParse(value?.ToString(), out Role role))
            {
                return role;
            }
            return Role.Waiter; // Default value
        }

        private User ReadUser(SqlDataReader reader)
        {
            try
            {
                int id = (int)reader["StaffID"];
                string name = (string)reader["Firstname"];
                string lastname = (string)reader["Lastname"];
                Role role = ParseRole(reader["Role"]);
                string password = (string)reader["Password"];

                return new User(id, name, lastname, role, password);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error reading user data: {ex.Message}", ex);
            }
        }

        private string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashBytes);
            }
        }

        public List<User> GetAll()
        {
            List<User> users = new List<User>();

            try
            {
                using SqlConnection connection = CreateConnection();
                string query = "SELECT StaffID, Firstname, Lastname, Role, Password FROM STAFF";
                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    User user = ReadUser(reader);
                    users.Add(user);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving all users: {ex.Message}", ex);
            }

            return users;
        }

        public User? GetById(int staffId)
        {
            try
            {
                using SqlConnection connection = CreateConnection();
                string query = "SELECT StaffID, Firstname, Lastname, Role, Password FROM STAFF WHERE StaffID = @StaffID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@StaffID", staffId);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return ReadUser(reader);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving user with ID {staffId}: {ex.Message}", ex);
            }

            return null;
        }

        public User? GetByLoginCredentials(string staffId, string password)
        {
            try
            {
                string hashedPassword = HashPassword(password); 
                using SqlConnection connection = CreateConnection();
                string query = "SELECT StaffID, Firstname, Lastname, Role, Password FROM STAFF WHERE StaffID = @StaffID AND Password = @Password";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@StaffID", staffId);
                command.Parameters.AddWithValue("@Password", hashedPassword);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return ReadUser(reader);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error authenticating user: {ex.Message}", ex);
            }

            return null;
        }

        public void UpdatePassword(int staffId, string newPassword)
        {
            try
            {
                using SqlConnection connection = CreateConnection();
                connection.Open();
                SqlCommand command = new SqlCommand(
                    "UPDATE STAFF SET Password = @Password WHERE StaffID = @StaffID", connection);
                command.Parameters.AddWithValue("@Password", newPassword);
                command.Parameters.AddWithValue("@StaffID", staffId);
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating password for user with ID {staffId}: {ex.Message}", ex);
            }
        } //Possible future implementation for password updates

        public void UpdatePasswords()
        {
            throw new NotImplementedException("This method should be implemented in the service layer, not repository.");
        }
    }
}