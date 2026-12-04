using Microsoft.EntityFrameworkCore;

namespace SparkleECom.Api.Ecom;

/// <summary>
/// Maps only the new storefront tables. It never includes the ERP model,
/// so Entity Framework cannot generate changes for the old tables.
/// </summary>
public class EcomDbContext : DbContext
{
    public EcomDbContext(DbContextOptions<EcomDbContext> options) : base(options)
    {
    }

    public DbSet<EcomCart> Carts { get; set; }
    public DbSet<EcomCartItem> CartItems { get; set; }
    public DbSet<EcomWishlist> Wishlists { get; set; }
    public DbSet<EcomStoreOrder> StoreOrders { get; set; }
    public DbSet<EcomStoreOrderItem> StoreOrderItems { get; set; }
    public DbSet<EcomBanner> Banners { get; set; }
    public DbSet<EcomProductPublish> ProductPublishes { get; set; }
    public DbSet<EcomWebhookSubscription> WebhookSubscriptions { get; set; }
    public DbSet<EcomWebhookDelivery> WebhookDeliveries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EcomCart>().ToTable("tblEcomCart");
        modelBuilder.Entity<EcomCartItem>().ToTable("tblEcomCartItem");
        modelBuilder.Entity<EcomWishlist>().ToTable("tblEcomWishlist");
        modelBuilder.Entity<EcomStoreOrder>().ToTable("tblEcomStoreOrder");
        modelBuilder.Entity<EcomStoreOrderItem>().ToTable("tblEcomStoreOrderItem");
        modelBuilder.Entity<EcomBanner>().ToTable("tblEcomBanner");
        modelBuilder.Entity<EcomProductPublish>().ToTable("tblEcomProductPublish");
        modelBuilder.Entity<EcomWebhookSubscription>().ToTable("tblEcomWebhookSubscription");
        modelBuilder.Entity<EcomWebhookDelivery>().ToTable("tblEcomWebhookDelivery");

        modelBuilder.Entity<EcomCart>()
            .HasMany(x => x.Items)
            .WithOne()
            .HasForeignKey(x => x.CartId);

        modelBuilder.Entity<EcomStoreOrder>()
            .HasMany(x => x.Items)
            .WithOne()
            .HasForeignKey(x => x.OrderId);

        modelBuilder.Entity<EcomCartItem>().Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<EcomStoreOrder>().Property(x => x.SubTotal).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<EcomStoreOrderItem>().Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<EcomProductPublish>().Property(x => x.WebsitePrice).HasColumnType("decimal(18,2)");
    }
}
