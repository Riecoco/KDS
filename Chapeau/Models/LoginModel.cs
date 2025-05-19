namespace Chapeau.Models
{
    public class LoginModel
    {
        public string StaffID { get; set; }
        public string Password { get; set; }

        public LoginModel() { }

        public LoginModel(string staffid, string password)
        {
            StaffID = staffid;
            Password = password;
        }
    }
}
