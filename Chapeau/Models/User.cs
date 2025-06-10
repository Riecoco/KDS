namespace Chapeau.Models
{
    public class User
    {
        public int StaffID { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Role { get; set; }
        public Role UserRole { get; set; }
        public string Password { get; set; }

        public User(int staffId, string firstname, string lastname, string role, string password)
        {
            StaffID = staffId;
            Firstname = firstname;
            Lastname = lastname;
            Role = role;
            Password = password;
        }

        public User(int staffId, string firstname, string lastname, Role userRole, string password)
        {
            StaffID = staffId;
            Firstname = firstname;
            Lastname = lastname;
            UserRole = userRole;
            Password = password;
        }

        public User() { }
    }
}
