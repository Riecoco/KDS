using Chapeau.Models;
using Chapeau.Repositories;
using System.Security.Cryptography;
using System.Text;

namespace Chapeau.Services
{
    public class UsersService : IUsersService
    {
        private readonly IUsersRepository _usersRepository;

        public UsersService(IUsersRepository usersRepository)
        {
            _usersRepository = usersRepository;
        }
        public List<User> GetAll()
        {
            return _usersRepository.GetAll();  
        }
        public User? GetById(int staffId)
        {
            return _usersRepository.GetById(staffId);
        }
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hasshBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hasshBytes);
            }
        }
        public User? GetByLoginCredentials(string staffId, string password)
        {
            string hashedPassword = HashPassword(password);
            return _usersRepository.GetByLoginCredentials(staffId, hashedPassword); //this ued to be staffId, HashPassword(password)
        }
        //Experiment to hash existing passwords
        public void UpdatePasswords()
        {
            var users = GetAll();

            foreach (var user in users)
            {
                // Hash the existing clear text password
                string hashedPassword = HashPassword(user.Password);

                // Call the custom update method
                _usersRepository.UpdatePassword(user.StaffID, hashedPassword);
            }
        }

        public string? GetRoleById(int staffId)
        {
            return _usersRepository.GetRoleById(staffId);
        }

    }
}
