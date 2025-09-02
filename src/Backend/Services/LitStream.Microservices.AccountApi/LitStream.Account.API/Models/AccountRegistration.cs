using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Account.API.Models
{
    public class AccountRegistration
    {

        [EmailAddress]
        public required string Email { get; set; }

        [PasswordPropertyText]
        [MinLength(6)]
        public required string Password { get; set; }

        [Compare(nameof(Password))]

        public required string ConfirmPassword { get; set; }

        public required UserRegistrationModel User { get; set; }
    }
}
