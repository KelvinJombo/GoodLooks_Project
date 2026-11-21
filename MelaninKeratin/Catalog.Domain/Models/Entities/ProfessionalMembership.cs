namespace Catalog.Domain.Models.Entities
{
    public sealed class ProfessionalMembership
    {
        public Guid TenantId { get; set; }
        public string ProfessionalUserId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime UpdatedAtUtc { get; set; }
    }
}
