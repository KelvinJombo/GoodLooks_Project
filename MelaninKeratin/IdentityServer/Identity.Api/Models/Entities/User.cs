using Microsoft.AspNetCore.Identity;

namespace Identity.Api.Models.Entities
{
    public class User : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string Address { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime UpdatedAtUtc { get; set; }

        public CustomerProfile? CustomerProfile { get; set; }

        public ProfessionalProfile? ProfessionalProfile { get; set; }
    }
}
