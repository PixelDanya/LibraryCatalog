namespace LibraryCatalog.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // "Reader", "Librarian", "Admin"
        public bool IsBlocked { get; set; }

        public User()
        {
            Login = string.Empty;
            Password = string.Empty;
            Role = "Reader";
            IsBlocked = false;
        }

        public User(int id, string login, string password, string role, bool isBlocked = false)
        {
            Id = id;
            Login = login;
            Password = password;
            Role = role;
            IsBlocked = isBlocked;
        }
    }
}