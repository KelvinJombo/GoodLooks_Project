using Duende.IdentityServer.EntityFramework.DbContexts;
using Duende.IdentityServer.EntityFramework.Mappers;
using Identity.Api.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Data;

public static class Seeder
{
    public static async Task SeedAllAsync(IServiceProvider serviceProvider)
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var services = scope.ServiceProvider;

        // 1. Apply migrations to all three databases/contexts.
        await services.GetRequiredService<AppDbContext>()
            .Database.MigrateAsync();

        await services.GetRequiredService<ConfigurationDbContext>()
            .Database.MigrateAsync();

        await services.GetRequiredService<PersistedGrantDbContext>()
            .Database.MigrateAsync();

        // 2. Seed ASP.NET Identity.
        var roleManager =
            services.GetRequiredService<RoleManager<IdentityRole>>();

        var userManager =
            services.GetRequiredService<UserManager<User>>();

        await SeedUsersAndRolesAsync(roleManager, userManager, services.GetRequiredService<IConfiguration>());

        // 3. Seed Duende configuration.
        var configContext =
            services.GetRequiredService<ConfigurationDbContext>();

        var db = services.GetRequiredService<AppDbContext>();
        var connection = db.Database.GetDbConnection();

        await SeedDuendeConfigurationAsync(configContext);
        
    }


    private static async Task SeedUsersAndRolesAsync(RoleManager<IdentityRole> roleManager, UserManager<User> userManager, IConfiguration configuration)
    {
        string[] roles =
        [
            "Admin",
        "Professional",
        "Customer"
        ];

        // 1. Create roles if they don't exist.
        foreach (var role in roles)
        {
            if (await roleManager.RoleExistsAsync(role))
                continue;

            var roleResult = await roleManager.CreateAsync(
                new IdentityRole(role));

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ",
                        roleResult.Errors.Select(e => e.Description)));
            }
        }

        // 2. Read administrator credentials from configuration.
        var email = configuration["SeedAdmin:Email"];
        var password = configuration["SeedAdmin:Password"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Seed administrator credentials are missing from configuration.");
        }

        // 3. Find or create the administrator.
        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
        {
            user = new User
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = "System",
                LastName = "Administrator",
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ",
                        result.Errors.Select(e => e.Description)));
            }
        }

        // 4. Ensure the administrator has the Admin role.
        if (!await userManager.IsInRoleAsync(user, "Admin"))
        {
            var result = await userManager.AddToRoleAsync(user, "Admin");

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ",
                        result.Errors.Select(e => e.Description)));
            }
        }
    }

    private static async Task SeedDuendeConfigurationAsync(
        ConfigurationDbContext context)
    {
        if (!await context.IdentityResources.AnyAsync())
        {
            foreach (var resource in DuendeConfig.GetIdentityResources)
            {
                context.IdentityResources.Add(resource.ToEntity());
            }
        }

        if (!await context.ApiScopes.AnyAsync())
        {
            foreach (var apiScope in DuendeConfig.GetApiScopes)
            {
                context.ApiScopes.Add(apiScope.ToEntity());
            }
        }

        if (!await context.Clients.AnyAsync())
        {
            foreach (var client in DuendeConfig.GetClients)
            {
                context.Clients.Add(client.ToEntity());
            }
        }

        await context.SaveChangesAsync();
    }
}