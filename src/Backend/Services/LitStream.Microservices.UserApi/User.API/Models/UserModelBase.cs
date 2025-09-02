namespace User.API.Models
{
    public class UserModelBase
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Phone { get; set; }
        public string? Description { get; set; }
    }
}
