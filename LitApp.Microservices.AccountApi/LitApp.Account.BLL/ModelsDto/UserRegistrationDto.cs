
namespace LitApp.Account.BLL.ModelsDto
{
    public class UserRegistrationDto
    {
        public Guid AccountId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Phone { get; set; }
        public string? Description { get; set; }
    }
}
