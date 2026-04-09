using Microsoft.EntityFrameworkCore;
using Restaurant_Demo2.Models;

namespace Restaurant_Demo2.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<Order> Orders { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MenuItem>().HasOne(x => x.Category).WithMany(v => v.MenuItems).HasForeignKey(c => c.CategoryId);

            modelBuilder.Entity<Order>().HasOne(x => x.MenuItem).WithMany(o=> o.Orders).HasForeignKey(o => o.MenuItemId);
        }
    }
}
