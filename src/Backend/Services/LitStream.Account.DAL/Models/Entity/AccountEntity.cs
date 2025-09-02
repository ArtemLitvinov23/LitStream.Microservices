using System.ComponentModel.DataAnnotations;

namespace LitApp.Account.DAL.Models.Entity
{
    public class AccountEntity
    {
        [Key]
        public Guid Id { get; set; }

        [EmailAddress]
        [Required]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public string? VerificationToken { get; set; }

        public DateTime? Verified { get; set; }

        public bool IsVerified { get; set; }

        public DateTime Created { get; }

        public DateTime? Updated { get; set; }

        public DateTime? TokenExpires { get; set; }

        public Guid UserId { get; set; }

        public AccountEntity()
        {
            Id = Guid.NewGuid();
            Created = DateTime.UtcNow;
        }

    }
}
