//using Chapeau.Models;

//namespace Chapeau.Services
//{
//    public interface IUsersService
//    {
//        List<User> GetAll();
//        User? GetById(int staffId);
//        User? GetByLoginCredentials(string staffId, string password);
//        void UpdatePasswords(); // Added to match usage in controller
//    }
//}

using Chapeau.Models;

namespace Chapeau.Services
{
    public interface IUsersService
    {
        List<User> GetAll();
        User? GetById(int staffId);
        User? GetByLoginCredentials(string staffId, string password);
        void UpdatePasswords();
        LoginResult AuthenticateUser(string staffId, string password);
    }

    public class LoginResult
    {
        public bool IsSuccessful { get; set; }
        public User? User { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public string RedirectAction { get; set; } = string.Empty;
        public string RedirectController { get; set; } = string.Empty;
    }
}