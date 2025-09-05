using Microsoft.EntityFrameworkCore;
using PROG7311_PART2.Models;

namespace PROG7311_PART2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // Define DbSets for tables
        public DbSet<User> Users { get; set; }
        public DbSet<Farmer> Farmers { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ✅ Explicitly map tables to prevent EF Core from recreating them
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Farmer>().ToTable("Farmers");
            modelBuilder.Entity<Employee>().ToTable("Employees");
            modelBuilder.Entity<Product>().ToTable("Products");

            // ✅ Ensure Username is Unique
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // ✅ Set Default Value for CreatedAt
            modelBuilder.Entity<User>()
                .Property(u => u.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            // ✅ Define One-to-One Relationship: User → Farmer
            modelBuilder.Entity<User>()
                .HasOne(u => u.FarmerProfile)
                .WithOne(f => f.User)
                .HasForeignKey<Farmer>(f => f.UserID);

            // ✅ Define One-to-One Relationship: User → Employee
            modelBuilder.Entity<User>()
                .HasOne(u => u.EmployeeProfile)
                .WithOne(e => e.User)
                .HasForeignKey<Employee>(e => e.UserID);

            // ✅ Define One-to-Many Relationship: Farmer → Products
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Farmer)
                .WithMany(f => f.Products)
                .HasForeignKey(p => p.FarmerID);
        }
    }
}