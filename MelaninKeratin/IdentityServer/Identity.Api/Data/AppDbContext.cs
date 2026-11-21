using Identity.Api.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Data
{
    public class AppDbContext : IdentityDbContext<User>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<CustomerProfile> CustomerProfiles => Set<CustomerProfile>();

        public DbSet<ProfessionalProfile> ProfessionalProfiles => Set<ProfessionalProfile>();

        public DbSet<Tenant> Tenants => Set<Tenant>();

        public DbSet<TenantProfessionalApplication> TenantProfessionalApplications
            => Set<TenantProfessionalApplication>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<CustomerProfile>(entity =>
            {
                entity.HasKey(x => x.UserId);

                entity.HasOne<User>()
                    .WithOne()
                    .HasForeignKey<CustomerProfile>(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<ProfessionalProfile>(entity =>
            {
                entity.HasKey(x => x.UserId);

                entity.HasOne<User>()
                    .WithOne()
                    .HasForeignKey<ProfessionalProfile>(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(x => x.TenantId);

                entity.HasOne<Tenant>()
                    .WithMany()
                    .HasForeignKey(x => x.TenantId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Tenant>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasIndex(x => x.Slug)
                    .IsUnique();

                entity.Property(x => x.Name)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(x => x.Slug)
                    .HasMaxLength(180)
                    .IsRequired();

                entity.Property(x => x.OwnerUserId)
                    .IsRequired();
            });

            builder.Entity<TenantProfessionalApplication>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasIndex(x => new
                {
                    x.TenantId,
                    x.ProfessionalUserId
                }).IsUnique();

                entity.HasOne<Tenant>()
                    .WithMany()
                    .HasForeignKey(x => x.TenantId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.Property(x => x.ProfessionalUserId)
                    .IsRequired();
            });



        }

    }

}
