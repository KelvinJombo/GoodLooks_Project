namespace Catalog.Domain.Models.Entities
{
    public sealed class TenantProfile
    {
        public Guid TenantId { get; set; }
        public string OwnerUserId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime UpdatedAtUtc { get; set; }
    }
}
