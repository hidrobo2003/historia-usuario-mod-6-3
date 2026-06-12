using Firmeza.Models;
using Firmeza.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Firmeza.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
    {
        await using var scope = services.CreateAsyncScope();

        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var roleName in RoleNames.All)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        var adminSection = configuration.GetSection("SeedAdmin");
        var enabled = adminSection.GetValue("Enabled", true);
        if (!enabled)
        {
            return;
        }

        var email = adminSection["Email"];
        var password = adminSection["Password"];
        var fullName = adminSection["FullName"] ?? "Administrador";

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var adminUser = await userManager.FindByEmailAsync(email);
        if (adminUser is null)
        {
            adminUser = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = fullName
            };

            var createResult = await userManager.CreateAsync(adminUser, password);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"No se pudo crear el usuario administrador: {string.Join(", ", createResult.Errors.Select(x => x.Description))}");
            }
        }

        if (!await userManager.IsInRoleAsync(adminUser, RoleNames.Administrator))
        {
            var addRoleResult = await userManager.AddToRoleAsync(adminUser, RoleNames.Administrator);
            if (!addRoleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"No se pudo asignar el rol administrador: {string.Join(", ", addRoleResult.Errors.Select(x => x.Description))}");
            }
        }
    }
}
