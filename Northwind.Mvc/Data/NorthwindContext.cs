using Microsoft.EntityFrameworkCore;
using Northwind.Mvc.Models;

namespace Northwind.Mvc.Data
{
    public class NorthwindContext : DbContext
    {
        public NorthwindContext(DbContextOptions<NorthwindContext> options)
            : base(options)
        {
        }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Shipper> Shippers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("Customers");
                entity.HasKey(e => e.CustomerID);

                entity.Property(e => e.CustomerID).HasColumnName("CustomerID");
                entity.Property(e => e.CompanyName).HasColumnName("CompanyName");
                entity.Property(e => e.ContactName).HasColumnName("ContactName");
                entity.Property(e => e.ContactTitle).HasColumnName("ContactTitle");
                entity.Property(e => e.Address).HasColumnName("Address");
                entity.Property(e => e.City).HasColumnName("City");
                entity.Property(e => e.Region).HasColumnName("Region");
                entity.Property(e => e.PostalCode).HasColumnName("PostalCode");
                entity.Property(e => e.Country).HasColumnName("Country");
                entity.Property(e => e.Phone).HasColumnName("Phone");
                entity.Property(e => e.Fax).HasColumnName("Fax");
            });

            modelBuilder.Entity<Shipper>(entity =>
            {
                entity.ToTable("Shippers");
                entity.HasKey(e => e.ShipperId);

                entity.Property(e => e.ShipperId).HasColumnName("ShipperID");
                entity.Property(e => e.CompanyName).HasColumnName("CompanyName");
                entity.Property(e => e.Phone).HasColumnName("Phone");
            });
        }
    }
}