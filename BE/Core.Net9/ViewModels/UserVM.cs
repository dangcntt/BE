using Core.Net9.Models.BaseModels;

namespace Core.Net9.ViewModels
{
    public class UserVM
    {
        public string Id { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        public byte[] PasswordSalt { get; set; }

        public byte[] PasswordHash { get; set; }

        public string newPass { get; set; }

        public string confirmPass { get; set; }
    }

    public class PassWorldNew
    {
        public User User {  get; set; } 

        public string NewPass { get; set; }
    }
}