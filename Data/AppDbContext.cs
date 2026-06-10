using Microsoft.EntityFrameworkCore;


    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>()
                .HasMany(o => o.items)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId);

            // SEED DATA
            modelBuilder.Entity<Order>()
                .HasData
                (
                    new Order { Id = 1, CustomerName = "John", OrderDate = new DateTime(2026,01,15), TotalAmount = 600, Status = "Completed" },
                    new Order { Id = 2, CustomerName = "Mary", OrderDate = new DateTime(2026, 05, 12), TotalAmount = 300, Status = "Pending" }
                );

            modelBuilder.Entity<OrderItem>().HasData
                (
                    new OrderItem { Id = 1, OrderId = 1, ProductName = "Laptop", Quantity = 1, UnitPrice = 600 },
                    new OrderItem { Id = 2, OrderId = 2, ProductName = "Mouse", Quantity = 2, UnitPrice = 150 }
                );
        }
    }
