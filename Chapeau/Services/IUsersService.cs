using Chapeau.Models;

namespace Chapeau.Services
{
    public interface IUsersService
    {
        List<User> GetAll();
        User? GetById(int staffId);
        User? GetByLoginCredentials(string staffId, string password);
        void UpdatePasswords(); // Added to match usage in controller
    }
}
