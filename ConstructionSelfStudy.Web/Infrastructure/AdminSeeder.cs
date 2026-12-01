using ConstructionSelfStudy.Data.Models;
using Microsoft.AspNetCore.Identity;

namespace ConstructionSelfStudy.Web.Infrastructure
{
    public static class UserSeeder
    {
        public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
        {
            using var scope = services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await SeedUserAsync(userManager, configuration, "AdminUser", "Администратор", "Administrator");
            await SeedUserAsync(userManager, configuration, "AuthorUser", "Тестов автор", "Author");
        }

        private static async Task SeedUserAsync(
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration,
            string sectionName,
            string fullName,
            string role)
        {
            string? email = configuration[$"{sectionName}:Email"];
            string? password = configuration[$"{sectionName}:Password"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return;

            if (await userManager.FindByEmailAsync(email) != null)
                return;

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, role);
            }
        }
    }
}