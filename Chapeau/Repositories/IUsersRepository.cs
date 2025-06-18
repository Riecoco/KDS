using Chapeau.Models;

namespace Chapeau.Repositories
{
    public interface IUsersRepository
    {
        List<User> GetAll();
        User? GetById(int staffId);
        User? GetByLoginCredentials(string staffId, string hashedPassword);
        void UpdatePassword(int staffid, string newPassword);
    }
}