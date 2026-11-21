using Catalog.Domain.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Catalog.Infrastructure.Data
{
    public class CatalogDbContext : DbContext
    {
        public CatalogDbContext(DbContextOptions<CatalogDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; } 
        public DbSet<Service> Services { get; set; }
        public DbSet<Photo> Photos { get; set; }
        public DbSet<TenantProfile> TenantProfiles => Set<TenantProfile>();
        public DbSet<ProfessionalMembership> ProfessionalMemberships => Set<ProfessionalMembership>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TenantProfile>(entity =>
            {
                entity.HasKey(x => x.TenantId);

                entity.Property(x => x.OwnerUserId)
                    .IsRequired();

                entity.Property(x => x.Name)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(x => x.Slug)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.HasIndex(x => x.Slug)
                    .IsUnique();
            });


            modelBuilder.Entity<ProfessionalMembership>(entity =>
            {
                entity.HasKey(x => new
                {
                    x.TenantId,
                    x.ProfessionalUserId
                });

                entity.Property(x => x.ProfessionalUserId)
                    .IsRequired();

                entity.Property(x => x.Status)
                    .HasMaxLength(30)
                    .IsRequired();
            });


        }
    }
}
