namespace User.API.Models
{
    public record UpdateUserDto(Guid AccountId, string? FirstName, string? LastName, string? Phone, string? Description) { }
}
