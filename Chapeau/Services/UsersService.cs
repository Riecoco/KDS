using Chapeau.Enums;
using Chapeau.Models;
using Chapeau.Repositories;
using System;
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
            try
            {
                return _usersRepository.GetAll();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public User? GetById(int staffId)
        {
            try
            {
                return _usersRepository.GetById(staffId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashBytes);
            }
        }

        public User? GetByLoginCredentials(string staffId, string password)
        {
            try
            {
                string hashedPassword = HashPassword(password);
                return _usersRepository.GetByLoginCredentials(staffId, hashedPassword);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdatePasswords()
        {
            try
            {
                var users = GetAll();

                foreach (var user in users)
                {
                    string hashedPassword = HashPassword(user.Password);
                    _usersRepository.UpdatePassword(user.StaffID, hashedPassword);
                }
            }
            catch (NotImplementedException)
            {
                throw new NotImplementedException("This method should be implemented in the service layer, not repository.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public LoginResult AuthenticateUser(string staffId, string password)
        {
            try
            {
                var user = GetByLoginCredentials(staffId, password);
                
                if (user == null)
                {
                    return new LoginResult
                    {
                        IsSuccessful = false,
                        ErrorMessage = "Invalid username or password. Check your credentials."
                    };
                }

                var result = new LoginResult
                {
                    IsSuccessful = true,
                    User = user
                };
                
                DetermineUserNavigation(user, result);
                
                return result;
            }
            catch (Exception ex)
            {
                return new LoginResult
                {
                    IsSuccessful = false,
                    ErrorMessage = $"Authentication error: {ex.Message}"
                };
            }
        }

        private void DetermineUserNavigation(User user, LoginResult result)
        {
            switch (user.Role)
            {
                case Role.Waiter:
                    result.RedirectAction = "ManageTables";
                    result.RedirectController = "Table";
                    break;
                case Role.Chef:
                case Role.Bartender:
                    result.RedirectAction = "Index";
                    result.RedirectController = "BarKitchen";
                    break;
                case Role.Manager:
                    result.RedirectAction = "Index";
                    result.RedirectController = "Home";
                    break;
                default:
                    result.RedirectAction = "Index";
                    result.RedirectController = "Home";
                    break;
            }
        }
    }
}