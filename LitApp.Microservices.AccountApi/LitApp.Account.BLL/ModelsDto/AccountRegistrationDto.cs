
namespace LitApp.Account.BLL.ModelsDto
{
    public class AccountRegistrationDto
    {
        public string? Email { get; set; }

        public string? Password { get; set; }

        public UserRegistrationDto? User { get; set; }

        public DateTime? Updated { get; set; }

        public DateTime? TokenExpires { get; set; }
    }
}
