using Catering.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Catering.Web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<ApplicationUser> Users { get; set; }

        public DbSet<CatererProfile> CatererProfiles { get; set; }

        public DbSet<MenuItem> MenuItems { get; set; }

        public DbSet<MenuTag> MenuTags { get; set; }

        public DbSet<MenuItemTag> MenuItemTags { get; set; }

        public DbSet<CustomizationGroup> CustomizationGroups { get; set; }

        public DbSet<CustomizationOption> CustomizationOptions { get; set; }

        public DbSet<Cart> Carts { get; set; }

        public DbSet<CartItem> CartItems { get; set; }

        public DbSet<CartItemCustomization> CartItemCustomizations { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        public DbSet<FavoriteMenu> FavoriteMenus { get; set; }

        public DbSet<FavoriteCaterer> FavoriteCaterers { get; set; }

        public DbSet<Coupon> Coupons { get; set; }

        public DbSet<PaymentTransaction> PaymentTransactions { get; set; }

        public DbSet<EmailLog> EmailLogs { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }

        public DbSet<OrderItemCustomization> OrderItemCustomizations { get; set; }

        public DbSet<Rating> Ratings { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<CallSession> CallSessions { get; set; }

        public DbSet<SystemLog> SystemLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // -------------------------
            // ApplicationUser
            // -------------------------
            modelBuilder.Entity<ApplicationUser>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<ApplicationUser>()
                .Property(u => u.FullName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<ApplicationUser>()
                .Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(150);

            modelBuilder.Entity<ApplicationUser>()
                .Property(u => u.Role)
                .IsRequired()
                .HasMaxLength(30);

            // -------------------------
            // CatererProfile
            // -------------------------
            modelBuilder.Entity<CatererProfile>()
                .HasOne(cp => cp.User)
                .WithOne(u => u.CatererProfile)
                .HasForeignKey<CatererProfile>(cp => cp.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CatererProfile>()
                .Property(cp => cp.BusinessName)
                .IsRequired()
                .HasMaxLength(150);

            modelBuilder.Entity<CatererProfile>()
                .Property(cp => cp.AverageRating)
                .HasPrecision(18, 2);

            modelBuilder.Entity<CatererProfile>()
                .Property(cp => cp.RevenueSimulation)
                .HasPrecision(18, 2);

            // -------------------------
            // MenuItem
            // -------------------------
            modelBuilder.Entity<MenuItem>()
                .HasOne(mi => mi.CatererProfile)
                .WithMany(cp => cp.MenuItems)
                .HasForeignKey(mi => mi.CatererProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MenuItem>()
                .Property(mi => mi.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<MenuItem>()
                .Property(mi => mi.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<MenuItem>()
                .Property(mi => mi.Description)
                .IsRequired()
                .HasMaxLength(1000);

            modelBuilder.Entity<MenuItem>()
                .Property(mi => mi.ImagePath)
                .IsRequired();

            modelBuilder.Entity<MenuItem>()
                .Property(mi => mi.Category)
                .HasConversion<string>();

            // -------------------------
            // MenuTag many-to-many
            // -------------------------
            modelBuilder.Entity<MenuItemTag>()
                .HasKey(mt => new { mt.MenuItemId, mt.MenuTagId });

            modelBuilder.Entity<MenuItemTag>()
                .HasOne(mt => mt.MenuItem)
                .WithMany(mi => mi.MenuItemTags)
                .HasForeignKey(mt => mt.MenuItemId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MenuItemTag>()
                .HasOne(mt => mt.MenuTag)
                .WithMany(t => t.MenuItemTags)
                .HasForeignKey(mt => mt.MenuTagId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MenuTag>()
                .Property(t => t.Name)
                .IsRequired()
                .HasMaxLength(50);

            // -------------------------
            // Customization
            // -------------------------
            modelBuilder.Entity<CustomizationGroup>()
                .HasOne(cg => cg.MenuItem)
                .WithMany(mi => mi.CustomizationGroups)
                .HasForeignKey(cg => cg.MenuItemId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CustomizationGroup>()
                .Property(cg => cg.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<CustomizationGroup>()
                .Property(cg => cg.SelectionType)
                .IsRequired()
                .HasMaxLength(30);

            modelBuilder.Entity<CustomizationOption>()
                .HasOne(co => co.CustomizationGroup)
                .WithMany(cg => cg.Options)
                .HasForeignKey(co => co.CustomizationGroupId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CustomizationOption>()
                .Property(co => co.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<CustomizationOption>()
                .Property(co => co.PriceModifier)
                .HasPrecision(18, 2);

            // -------------------------
            // Cart
            // -------------------------
            modelBuilder.Entity<Cart>()
                .HasOne(c => c.User)
                .WithMany(u => u.Carts)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Cart)
                .WithMany(c => c.CartItems)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.MenuItem)
                .WithMany(mi => mi.CartItems)
                .HasForeignKey(ci => ci.MenuItemId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CartItem>()
                .Property(ci => ci.UnitPriceSnapshot)
                .HasPrecision(18, 2);

            modelBuilder.Entity<CartItem>()
                .Property(ci => ci.CustomizationTotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<CartItem>()
                .Property(ci => ci.Subtotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<CartItemCustomization>()
                .HasOne(cic => cic.CartItem)
                .WithMany(ci => ci.Customizations)
                .HasForeignKey(cic => cic.CartItemId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CartItemCustomization>()
                .HasOne(cic => cic.CustomizationOption)
                .WithMany()
                .HasForeignKey(cic => cic.CustomizationOptionId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CartItemCustomization>()
                .Property(cic => cic.OptionNameSnapshot)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<CartItemCustomization>()
                .Property(cic => cic.PriceModifierSnapshot)
                .HasPrecision(18, 2);

            // -------------------------
            // Order
            // -------------------------
            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.CatererProfile)
                .WithMany(cp => cp.Orders)
                .HasForeignKey(o => o.CatererProfileId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.Status)
                .IsRequired()
                .HasMaxLength(30);

            modelBuilder.Entity<Order>()
                .Property(o => o.PaymentStatus)
                .IsRequired()
                .HasMaxLength(30);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.MenuItem)
                .WithMany(mi => mi.OrderItems)
                .HasForeignKey(oi => oi.MenuItemId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.MenuItemNameSnapshot)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.CustomizationTotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.Subtotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItemCustomization>()
                .HasOne(oic => oic.OrderItem)
                .WithMany(oi => oi.Customizations)
                .HasForeignKey(oic => oic.OrderItemId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItemCustomization>()
                .HasOne(oic => oic.CustomizationOption)
                .WithMany()
                .HasForeignKey(oic => oic.CustomizationOptionId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<OrderItemCustomization>()
                .Property(oic => oic.OptionNameSnapshot)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<OrderItemCustomization>()
                .Property(oic => oic.PriceModifierSnapshot)
                .HasPrecision(18, 2);

            // -------------------------
            // Rating
            // -------------------------
            modelBuilder.Entity<Rating>()
                .HasOne(r => r.Order)
                .WithMany(o => o.Ratings)
                .HasForeignKey(r => r.OrderId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Rating>()
                .HasOne(r => r.OrderItem)
                .WithMany(oi => oi.Ratings)
                .HasForeignKey(r => r.OrderItemId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Rating>()
                .HasOne(r => r.User)
                .WithMany(u => u.Ratings)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Rating>()
                .HasOne(r => r.MenuItem)
                .WithMany(mi => mi.Ratings)
                .HasForeignKey(r => r.MenuItemId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Rating>()
                .HasOne(r => r.CatererProfile)
                .WithMany(cp => cp.Ratings)
                .HasForeignKey(r => r.CatererProfileId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Rating>()
                .Property(r => r.Comment)
                .HasMaxLength(1000);

            // One rating per order item by one user
            modelBuilder.Entity<Rating>()
                .HasIndex(r => new { r.OrderItemId, r.UserId })
                .IsUnique();

            // -------------------------
// CallSession
// -------------------------
modelBuilder.Entity<CallSession>()
    .HasOne(cs => cs.Order)
    .WithMany()
    .HasForeignKey(cs => cs.OrderId)
    .OnDelete(DeleteBehavior.NoAction);

modelBuilder.Entity<CallSession>()
    .HasOne(cs => cs.User)
    .WithMany()
    .HasForeignKey(cs => cs.UserId)
    .OnDelete(DeleteBehavior.NoAction);

modelBuilder.Entity<CallSession>()
    .HasOne(cs => cs.CatererProfile)
    .WithMany()
    .HasForeignKey(cs => cs.CatererProfileId)
    .OnDelete(DeleteBehavior.NoAction);

modelBuilder.Entity<CallSession>()
    .Property(cs => cs.RoomName)
    .IsRequired()
    .HasMaxLength(100);

modelBuilder.Entity<CallSession>()
    .HasIndex(cs => cs.RoomName)
    .IsUnique();


// -------------------------
// ChatMessage
// -------------------------
modelBuilder.Entity<ChatMessage>()
    .HasOne(cm => cm.CallSession)
    .WithMany(cs => cs.Messages)
    .HasForeignKey(cm => cm.CallSessionId)
    .OnDelete(DeleteBehavior.Cascade);

modelBuilder.Entity<ChatMessage>()
    .HasOne(cm => cm.SenderUser)
    .WithMany()
    .HasForeignKey(cm => cm.SenderUserId)
    .OnDelete(DeleteBehavior.NoAction);

modelBuilder.Entity<ChatMessage>()
    .Property(cm => cm.Message)
    .IsRequired()
    .HasMaxLength(1000);
    // -------------------------
// Notification
// -------------------------
modelBuilder.Entity<Notification>()
    .HasOne(n => n.User)
    .WithMany()
    .HasForeignKey(n => n.UserId)
    .OnDelete(DeleteBehavior.Cascade);

modelBuilder.Entity<Notification>()
    .Property(n => n.Title)
    .IsRequired()
    .HasMaxLength(150);

modelBuilder.Entity<Notification>()
    .Property(n => n.Message)
    .IsRequired()
    .HasMaxLength(1000);

modelBuilder.Entity<Notification>()
    .Property(n => n.Type)
    .IsRequired()
    .HasMaxLength(50);

// -------------------------
// Favorites
// -------------------------
modelBuilder.Entity<FavoriteMenu>()
    .HasOne(f => f.User)
    .WithMany()
    .HasForeignKey(f => f.UserId)
    .OnDelete(DeleteBehavior.Cascade);

modelBuilder.Entity<FavoriteMenu>()
    .HasOne(f => f.MenuItem)
    .WithMany()
    .HasForeignKey(f => f.MenuItemId)
    .OnDelete(DeleteBehavior.NoAction);

modelBuilder.Entity<FavoriteMenu>()
    .HasIndex(f => new { f.UserId, f.MenuItemId })
    .IsUnique();

modelBuilder.Entity<FavoriteCaterer>()
    .HasOne(f => f.User)
    .WithMany()
    .HasForeignKey(f => f.UserId)
    .OnDelete(DeleteBehavior.Cascade);

modelBuilder.Entity<FavoriteCaterer>()
    .HasOne(f => f.CatererProfile)
    .WithMany()
    .HasForeignKey(f => f.CatererProfileId)
    .OnDelete(DeleteBehavior.NoAction);

modelBuilder.Entity<FavoriteCaterer>()
    .HasIndex(f => new { f.UserId, f.CatererProfileId })
    .IsUnique();

// -------------------------
// Coupon
// -------------------------
modelBuilder.Entity<Coupon>()
    .HasIndex(c => c.Code)
    .IsUnique();

modelBuilder.Entity<Coupon>()
    .Property(c => c.Code)
    .IsRequired()
    .HasMaxLength(30);

modelBuilder.Entity<Coupon>()
    .Property(c => c.DiscountType)
    .IsRequired()
    .HasMaxLength(20);

modelBuilder.Entity<Coupon>()
    .Property(c => c.DiscountValue)
    .HasPrecision(18, 2);

modelBuilder.Entity<Coupon>()
    .Property(c => c.MinimumOrderAmount)
    .HasPrecision(18, 2);

// -------------------------
// PaymentTransaction
// -------------------------
modelBuilder.Entity<PaymentTransaction>()
    .HasOne(p => p.Order)
    .WithMany()
    .HasForeignKey(p => p.OrderId)
    .OnDelete(DeleteBehavior.NoAction);

modelBuilder.Entity<PaymentTransaction>()
    .HasOne(p => p.User)
    .WithMany()
    .HasForeignKey(p => p.UserId)
    .OnDelete(DeleteBehavior.NoAction);

modelBuilder.Entity<PaymentTransaction>()
    .Property(p => p.Amount)
    .HasPrecision(18, 2);

modelBuilder.Entity<PaymentTransaction>()
    .Property(p => p.Status)
    .IsRequired()
    .HasMaxLength(30);

modelBuilder.Entity<PaymentTransaction>()
    .Property(p => p.PaymentMethod)
    .IsRequired()
    .HasMaxLength(30);

modelBuilder.Entity<PaymentTransaction>()
    .Property(p => p.CardLastFourDigits)
    .HasMaxLength(20);

// -------------------------
// EmailLog
// -------------------------
modelBuilder.Entity<EmailLog>()
    .HasOne(e => e.User)
    .WithMany()
    .HasForeignKey(e => e.UserId)
    .OnDelete(DeleteBehavior.SetNull);

modelBuilder.Entity<EmailLog>()
    .HasOne(e => e.Order)
    .WithMany()
    .HasForeignKey(e => e.OrderId)
    .OnDelete(DeleteBehavior.NoAction);

modelBuilder.Entity<EmailLog>()
    .Property(e => e.RecipientEmail)
    .IsRequired()
    .HasMaxLength(200);

modelBuilder.Entity<EmailLog>()
    .Property(e => e.Subject)
    .IsRequired()
    .HasMaxLength(200);

modelBuilder.Entity<EmailLog>()
    .Property(e => e.Status)
    .IsRequired()
    .HasMaxLength(30);

modelBuilder.Entity<EmailLog>()
    .Property(e => e.ErrorMessage)
    .HasMaxLength(1000);

            // -------------------------
            // SystemLog
            // -------------------------
            modelBuilder.Entity<SystemLog>()
                .HasOne(sl => sl.User)
                .WithMany()
                .HasForeignKey(sl => sl.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<SystemLog>()
                .Property(sl => sl.Action)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<SystemLog>()
                .Property(sl => sl.Description)
                .IsRequired()
                .HasMaxLength(1000);

            modelBuilder.Entity<SystemLog>()
                .Property(sl => sl.Level)
                .IsRequired()
                .HasMaxLength(30);
        }
    }
}