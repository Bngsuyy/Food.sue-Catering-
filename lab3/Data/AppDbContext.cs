using lab3.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace lab3.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ImageModel> Images { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<AppUser>()
                   .Property(u => u.ProfilePhoto)
                   .HasColumnType("varbinary(max)");

            builder.Entity<ImageModel>()
                   .Property(i => i.Data)
                   .HasColumnType("varbinary(max)");
        }
    }
}