using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Account.API.Models
{
    public class AuthModel
    {
        [EmailAddress]
        public required string Email { get; set; }
        [PasswordPropertyText]
        public required string Password { get; set; }
    }
}
