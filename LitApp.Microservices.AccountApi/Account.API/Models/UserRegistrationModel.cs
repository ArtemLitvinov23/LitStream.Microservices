using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Account.API.Models
{
    public class UserRegistrationModel
    {
        [JsonIgnore]
        public Guid AccountId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        [Phone]
        public string? Phone { get; set; }
        public string? Description { get; set; }
    }
}
