using Catering.Web.Models;

namespace Catering.Web.Data
{
    public static class DbSeeder
    {
        public static void SeedAdminUser(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
            var adminEmail = configuration["SeedAdmin:Email"];
            var adminPassword = configuration["SeedAdmin:Password"];

            if (string.IsNullOrWhiteSpace(adminEmail) ||
                string.IsNullOrWhiteSpace(adminPassword))
            {
                return;
            }

            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var existingAdmin = context.Users.FirstOrDefault(u => u.Email == adminEmail);

            if (existingAdmin != null)
            {
                return;
            }

            var adminUser = new ApplicationUser
            {
                FullName = "Food.sue Admin",
                Email = adminEmail,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(adminPassword),
                Role = "Admin",
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            context.Users.Add(adminUser);
            context.SaveChanges();
        }
    }
}
