namespace Identity.Api.Models.Entities
{
    public class CustomerProfile
    {
        public string UserId { get; private set; } = string.Empty;

        public string? ProfilePhotoUrl { get; private set; }

        public DateTime CreatedAtUtc { get; private set; }

        public DateTime UpdatedAtUtc { get; private set; }

        private CustomerProfile() { }

        public CustomerProfile(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required.");

            UserId = userId;
            CreatedAtUtc = DateTime.UtcNow;
            UpdatedAtUtc = CreatedAtUtc;
        }

        public void UpdateProfile(string? profilePhotoUrl)
        {
            ProfilePhotoUrl = profilePhotoUrl;
            UpdatedAtUtc = DateTime.UtcNow;
        }
    }
}
