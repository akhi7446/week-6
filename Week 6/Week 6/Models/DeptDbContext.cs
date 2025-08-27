using Microsoft.EntityFrameworkCore;

namespace DeptApi.Models
{
    public class DeptDbContext : DbContext
    {
        public DeptDbContext(DbContextOptions<DeptDbContext> options) : base(options) { }

        public DbSet<Dept> Departments => Set<Dept>();
        public DbSet<Manager> Managers => Set<Manager>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Relationship: Dept requires a Manager (no cascade delete on manager removal)
            modelBuilder.Entity<Dept>()
                .HasOne(d => d.Manager)
                .WithMany(m => m.Departments)
                .HasForeignKey(d => d.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Optional: simple seed to help you test quickly (comment out if not desired)
            // modelBuilder.Entity<Manager>().HasData(
            //     new Manager { ManagerId = 1, FirstName = "Alice", LastName = "Wong" },
            //     new Manager { ManagerId = 2, FirstName = "Bob", LastName = "Singh" }
            // );
        }
    }
}
