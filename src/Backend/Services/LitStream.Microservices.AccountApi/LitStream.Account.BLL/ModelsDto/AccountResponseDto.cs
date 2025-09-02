

namespace LitApp.Account.BLL.ModelsDto
{
    public class AccountResponseDto
    {
        public Guid Id { get; set; }

        public UserDto? User { get; set; }

        public string? Email { get; set; }

        public DateTime Created { get; set; }

        public DateTime? Updated { get; set; }

        public DateTime? TokenExpires { get; set; }

    }
}
