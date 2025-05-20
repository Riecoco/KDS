using Chapeau.Models;

namespace Chapeau.Repositories
{
    public interface IUsersRepository
    {
        List<User> GetAll();
        User? GetById(int staffId);
        User? GetByLoginCredentials(string staffId, string password);
        public void UpdatePassword(int staffid, string newPassword);
        void UpdatePasswords();

        //added by Nana Yaa, uses the logged in user's id to lookup the person's corresponding role in the database
        string? GetRoleById(int staffId);
    }
}
