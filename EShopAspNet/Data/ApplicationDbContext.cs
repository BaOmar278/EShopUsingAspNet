using Microsoft.EntityFrameworkCore;

namespace EShopAspNet.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<EShopAspNet.Models.Customer> Customers { get; set; }
        public DbSet<EShopAspNet.Models.Product> Products { get; set; }
        public DbSet<EShopAspNet.Models.Category> Categories { get; set; }
        public DbSet<EShopAspNet.Models.Order> Orders { get; set; }
        public DbSet<EShopAspNet.Models.OrderItem> OrderItems { get; set; }
        public DbSet<EShopAspNet.Models.Review> Reviews { get; set; }
        public DbSet<EShopAspNet.Models.ShippingAddress> ShippingAddresses { get; set; }
        public DbSet<EShopAspNet.Models.PaymenInfo> PaymenInfos { get; set; }
    }
}
