using Microsoft.AspNetCore.Identity;

namespace RepairFlow.Web.Data;

public static class IdentityDataSeeder
{
    public static readonly string[] Roles =
    [
        "Administrador",
        "Recepcionista",
        "Tecnico"
    ];

    public static async Task InitializeAsync(
        IServiceProvider services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        foreach (var roleName in Roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
                EnsureSucceeded(roleResult, $"create role '{roleName}'");
            }
        }

        if (!environment.IsDevelopment())
        {
            return;
        }

        foreach (var roleName in Roles)
        {
            var sectionName = $"DemoUsers:{roleName}";
            var email = configuration[$"{sectionName}:Email"];
            var password = configuration[$"{sectionName}:Password"];

            if (string.IsNullOrWhiteSpace(email))
            {
                throw new InvalidOperationException($"Missing configuration '{sectionName}:Email'.");
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException($"Missing user-secret '{sectionName}:Password'.");
            }

            var user = await userManager.FindByEmailAsync(email);

            if (user is null)
            {
                user = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var createResult = await userManager.CreateAsync(user, password);
                EnsureSucceeded(createResult, $"create demo user '{email}'");
            }
            else
            {
                var changed = false;

                if (!user.EmailConfirmed)
                {
                    user.EmailConfirmed = true;
                    changed = true;
                }

                if (changed)
                {
                    var updateResult = await userManager.UpdateAsync(user);
                    EnsureSucceeded(updateResult, $"update demo user '{email}'");
                }

                if (!await userManager.CheckPasswordAsync(user, password))
                {
                    var resetToken = await userManager.GeneratePasswordResetTokenAsync(user);
                    var passwordResult = await userManager.ResetPasswordAsync(user, resetToken, password);
                    EnsureSucceeded(passwordResult, $"update password for demo user '{email}'");
                }
            }

            if (!await userManager.IsInRoleAsync(user, roleName))
            {
                var roleResult = await userManager.AddToRoleAsync(user, roleName);
                EnsureSucceeded(roleResult, $"assign role '{roleName}' to demo user '{email}'");
            }
        }
    }

    private static void EnsureSucceeded(IdentityResult result, string action)
    {
        if (result.Succeeded)
        {
            return;
        }

        var errors = string.Join("; ", result.Errors.Select(error => error.Description));
        throw new InvalidOperationException($"Failed to {action}: {errors}");
    }
}
