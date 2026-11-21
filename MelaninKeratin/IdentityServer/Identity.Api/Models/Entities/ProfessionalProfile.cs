using Identity.Api.Models.Enums;

namespace Identity.Api.Models.Entities
{
    public class ProfessionalProfile
    {
        public string UserId { get; private set; } = string.Empty;

        // Null until the professional joins or creates an approved tenant.
        public Guid? TenantId { get; private set; }

        public string ProfessionalTitle { get; private set; } = string.Empty;

        public string? Biography { get; private set; }

        public string? ProfilePhotoUrl { get; private set; }

        public string TimeZoneId { get; private set; } = "Africa/Lagos";

        public DateTime CreatedAtUtc { get; private set; }

        public DateTime UpdatedAtUtc { get; private set; }

        private ProfessionalProfile() { }

        public ProfessionalProfile(
            string userId,
            string professionalTitle,
            string timeZoneId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required.");

            if (string.IsNullOrWhiteSpace(professionalTitle))
                throw new ArgumentException("Professional title is required.");

            if (string.IsNullOrWhiteSpace(timeZoneId))
                throw new ArgumentException("Timezone is required.");

            UserId = userId;
            ProfessionalTitle = professionalTitle;
            TimeZoneId = timeZoneId;

            CreatedAtUtc = DateTime.UtcNow;
            UpdatedAtUtc = CreatedAtUtc;
        }

        public void UpdateProfile(string professionalTitle, string? biography, string? profilePhotoUrl, string timeZoneId)
        {
            if (string.IsNullOrWhiteSpace(professionalTitle))
                throw new ArgumentException("Professional title is required.");

            if (string.IsNullOrWhiteSpace(timeZoneId))
                throw new ArgumentException("Timezone is required.");

            ProfessionalTitle = professionalTitle;
            Biography = biography;
            ProfilePhotoUrl = profilePhotoUrl;
            TimeZoneId = timeZoneId;

            UpdatedAtUtc = DateTime.UtcNow;
        }

        public void AssignToTenant(Guid tenantId)
        {
            if (tenantId == Guid.Empty)
                throw new ArgumentException("Tenant ID is required.");

            TenantId = tenantId;
            UpdatedAtUtc = DateTime.UtcNow;
        }
    }
}
