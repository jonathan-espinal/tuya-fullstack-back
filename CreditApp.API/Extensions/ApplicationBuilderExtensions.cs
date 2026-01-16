using CreditApp.Common.Entities;
using Microsoft.AspNetCore.Identity;


namespace CreditApp.API.Extensions;


public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UseSeedTestUser(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        if (!roleManager.RoleExistsAsync("Admin").GetAwaiter().GetResult())
        {
            roleManager.CreateAsync(new IdentityRole("Admin")).GetAwaiter().GetResult();
        }

        CreateUser("TestUserA", userManager, config);
        CreateUser("TestUserB", userManager, config);

        return app;
    }


    private static void CreateUser(string userPrefx, UserManager<ApplicationUser> userManager, IConfiguration config)
    {
        var testUser = userManager.FindByEmailAsync(config[$"{userPrefx}:Email"]!).GetAwaiter().GetResult();
        if (testUser == null)
        {
            var user = new ApplicationUser
            {
                Id = config[$"{userPrefx}:Id"]!,
                UserName = config[$"{userPrefx}:Email"]!,
                Email = config[$"{userPrefx}:Email"]!,
                FirstName = config[$"{userPrefx}:FirstName"]!,
                LastName = config[$"{userPrefx}:LastName"]!,
                EmailConfirmed = true
            };

            var result = userManager.CreateAsync(user, config[$"{userPrefx}:Password"]!).GetAwaiter().GetResult();
            if (result.Succeeded)
            {
                userManager.AddToRoleAsync(user, "Admin").GetAwaiter().GetResult();
            }
        }
    }
}
