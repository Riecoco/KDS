using Microsoft.Data.SqlClient;
using Chapeau.Models;
using System.Security.Cryptography; //Experiment to hash passwords
using System.Text;

namespace Chapeau.Repositories
{
    public class DbUsersRepository : IUsersRepository
    {
        private readonly string? _connectionString;

        public DbUsersRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("g3project");
        }

        private User ReadUser(SqlDataReader reader)
        {
            int id = (int)reader["StaffID"];
            string name = (string)reader["Firstname"];
            string lastname = (string)reader["Lastname"];
            string role = (string)reader["Role"];
            string password = (string)reader["Password"];

            return new User(id, name, lastname, role, password);
        }

        private string HashPassword(string password) //Experiment to hash passwords
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashBytes);
            }
        }

        public List<User> GetAll()
        {
            List<User> users = new List<User>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT StaffID, Firstname, Lastname, Role, Password FROM STAFF";
                SqlCommand command = new SqlCommand(query, connection);

                command.Connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    User user = ReadUser(reader);
                    users.Add(user);
                }
                reader.Close();
            }
            return users;
        }

        public User GetById(int StaffID)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT StaffID, Firstname, Lastname, Role, Password FROM STAFF WHERE StaffID = @StaffID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@StaffID", StaffID);

                command.Connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return ReadUser(reader);
                }
                else
                {
                    return null;
                }
            }
        }
        //Experiment to hash passwords

        public User? GetByLoginCredentials(string staffid, string password)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string hashedPassword = HashPassword(password); // Hash the input password
                string query = "SELECT StaffID, Firstname, Lastname, Role, Password FROM STAFF WHERE StaffID = @StaffID AND Password = @Password";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@StaffID", staffid);
                command.Parameters.AddWithValue("@Password", hashedPassword); // Compare hashed input

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return ReadUser(reader);
                }
                else
                {
                    return null;
                }
            }
        }
        public void UpdatePassword(int staffId, string newPassword)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand(
                    "UPDATE STAFF SET Password = @Password WHERE StaffID = @StaffID", connection);
                command.Parameters.AddWithValue("@Password", newPassword);
                command.Parameters.AddWithValue("@StaffID", staffId);
                command.ExecuteNonQuery();
            }
        }
        public void UpdatePasswords()
        {
            var users = GetAll();
            foreach (var user in users)
            {
                // Only hash if not already hashed (SHA256 Base64 = 44 chars)
                if (user.Password.Length != 44)
                {
                    string hashedPassword = HashPassword(user.Password);
                    UpdatePassword(user.StaffID, hashedPassword);
                }
            }
        }

        public string? GetRoleById(int staffId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT Role FROM STAFF WHERE StaffID = @StaffId";
                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@StaffId", staffId);
                command.Connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return (string)reader["Role"];
                }
                else return null;
            }
        }
    }
}
