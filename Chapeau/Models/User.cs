using Chapeau.Enums;

namespace Chapeau.Models
{
    public class User
    {
        public int StaffID { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public Role Role { get; set; }
        public string Password { get; set; }

        public User(int staffId, string firstname, string lastname, Role role, string password)
        {
            StaffID = staffId;
            Firstname = firstname;
            Lastname = lastname;
            Role = role;
            Password = password;
        }
        public User() { }
    }
}
