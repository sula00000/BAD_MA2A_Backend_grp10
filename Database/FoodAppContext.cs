using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using BAD_MA2A_Solution_grp10.Models;

namespace BAD_MA2A_Solution_grp10.Data
{
    public class FoodAppContext : IdentityDbContext<ApplicationUser>
    {
        public FoodAppContext(DbContextOptions<FoodAppContext> options) : base(options)
        {
        }

        public DbSet<Cook> Cooks { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Cyclist> Cyclists { get; set; }
        public DbSet<Dish> dishes { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDish> OrderDishes { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<Rute> Ruter { get; set; }
        public DbSet<Rating> Ratings { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ⭐ Fix til decimal-problem i Rating.Stjerner:
            builder.Entity<Rating>()
                .Property(r => r.Stjerner)
                .HasColumnType("decimal(4,2)");
        }
    }
}
