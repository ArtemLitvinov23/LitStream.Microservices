namespace Account.API.Models
{
    public class AccountResponseModel
    {
        public Guid Id { get; set; }

        public UserResponseModel? User { get; set; }

        public string? Email { get; set; }

        public DateTime Created { get; set; }

        public DateTime? Updated { get; set; }

        public DateTime? TokenExpires { get; set; }

    }
}
