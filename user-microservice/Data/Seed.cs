using Microsoft.AspNetCore.Identity;
using user_microservice.Models;

namespace user_microservice.Data
{
    public class Seed
    {
        public static async Task SeedUsersAndRolesAsync(IApplicationBuilder applicationBuilder, bool includeTestUsers)
        {
            using (var serviceScope = applicationBuilder.ApplicationServices.CreateScope())
            {
                //Roles
                //update
                var roleManager = serviceScope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

                if (!await roleManager.RoleExistsAsync(UserRoles.Admin))
                    await roleManager.CreateAsync(new IdentityRole(UserRoles.Admin));
                if (!await roleManager.RoleExistsAsync(UserRoles.User))
                    await roleManager.CreateAsync(new IdentityRole(UserRoles.User));
                if (!await roleManager.RoleExistsAsync(UserRoles.Moderator))
                    await roleManager.CreateAsync(new IdentityRole(UserRoles.Moderator));

                var userManager = serviceScope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

                if(userManager.Users.Any())
                {
                    return;
                }

                var configuration = serviceScope.ServiceProvider.GetRequiredService<IConfiguration>();
                string adminUserEmail = configuration["Seed:AdminEmail"] ?? "admin@mail.com";
                // Poza Development hasło admina musi przyjść z env (Seed__AdminPassword), inaczej serwis nie startuje
                string adminPassword = configuration["Seed:AdminPassword"] is { Length: > 0 } configured
                    ? configured
                    : includeTestUsers
                        ? "Abc-1234"
                        : throw new InvalidOperationException("Seed:AdminPassword is not set.");

                var adminUser = await userManager.FindByEmailAsync(adminUserEmail);
                if (adminUser == null)
                {
                    var newAdminUser = new AppUser()
                    {
                        UserName = "admin",
                        Email = adminUserEmail,
                        EmailConfirmed = true
                    };
                    var created = await userManager.CreateAsync(newAdminUser, adminPassword);
                    if (!created.Succeeded)
                    {
                        throw new InvalidOperationException("Admin account not created: "
                            + string.Join(" ", created.Errors.Select(e => e.Description)));
                    }
                    await userManager.AddToRoleAsync(newAdminUser, UserRoles.Admin);
                }

                if (!includeTestUsers)
                {
                    return;
                }

                string appUserEmail = "user@mail.com";

                var appUser = await userManager.FindByEmailAsync(appUserEmail);
                if (appUser == null)
                {
                    var newAppUser = new AppUser()
                    {
                        UserName = "user",
                        Email = appUserEmail,
                        EmailConfirmed = true,
                    };
                    await userManager.CreateAsync(newAppUser, "Abc-1234");
                    await userManager.AddToRoleAsync(newAppUser, UserRoles.User);
                }

                string modEmail = "mod@mail.com";

                var mod = await userManager.FindByEmailAsync(modEmail);
                if (mod == null)
                {
                    var newMod = new AppUser()
                    {
                        UserName = "mod",
                        Email = modEmail,
                        EmailConfirmed = true,
                    };
                    await userManager.CreateAsync(newMod, "Abc-12345");
                    await userManager.AddToRoleAsync(newMod, UserRoles.User);
                    await userManager.AddToRoleAsync(newMod, UserRoles.Moderator);
                }
            }
        }
    }
}
