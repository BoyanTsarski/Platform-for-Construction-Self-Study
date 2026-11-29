using ConstructionSelfStudy.Data.Models;
using Microsoft.AspNetCore.Identity;

namespace ConstructionSelfStudy.Web.Infrastructure
{
    public static class AdminSeeder
    {
        public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
        {
            using var scope = services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            string? email = configuration["AdminUser:Email"];
            string? password = configuration["AdminUser:Password"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return; 
            }

            var existing = await userManager.FindByEmailAsync(email);
            if (existing != null)
            {
                return; 
            }

            var admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = "Администратор",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, password);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Administrator");
            }
        }
    }
}