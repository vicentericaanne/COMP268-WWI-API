using global::DemoWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoWebAPI.Data
{
    public class AppDbContext : DbContext
    {
        //constructor, loads in options which can be customized
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        //declare DBSet, which is based off a model
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
    }
}
