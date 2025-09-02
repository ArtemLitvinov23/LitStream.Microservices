

using System.Text.Json.Serialization;

namespace LitApp.Account.BLL.ModelsDto
{
    public record UpdateUserDto(string? FirstName, string? LastName, string? Phone, string? Description)
    {
     [JsonIgnore]
     public Guid AccountId {  get; set; }
    }
}
