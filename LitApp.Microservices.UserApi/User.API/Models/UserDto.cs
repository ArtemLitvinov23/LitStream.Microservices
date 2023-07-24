namespace User.API.Models
{
    public record UserDto(Guid AccountId, string? FirstName, string? LastName, string? Phone, string? Description)
    {
        public Guid Id { get; set; }
    }
}
