using EntityFrameworkSample.Entities;
using EntityFrameworkSample.TPH;
using EntityFrameworkSample.TPT;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkSample.Data;

public class ShopDbContext : DbContext
{
    public ShopDbContext(DbContextOptions<ShopDbContext> options) : base(options) { }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(c =>
        {
            c.OwnsOne(x => x.ShippingAddress);
        });


        // Both entities map to the SAME physical table: "Products"
        modelBuilder.Entity<Product>(b =>
        {
            b.ToTable("Products");
            b.HasKey(p => p.Id);

            b.Property(p => p.Name).IsRequired().HasMaxLength(200);
            b.Property(p => p.Price).HasPrecision(18, 2);

            // 1:1 with shared PK — this is the table splitting link
            b.HasOne(p => p.Detail)
             .WithOne(d => d.Product)
             .HasForeignKey<ProductDetail>(d => d.Id); // shared key
        });

        modelBuilder.Entity<ProductDetail>(b =>
        {
            b.ToTable("Products"); // <- same table again
            b.HasKey(d => d.Id);

            b.Property(d => d.Description).HasMaxLength(2000);
            b.Property(d => d.WeightKg).HasPrecision(9, 3);
            b.Property(d => d.Dimensions).HasMaxLength(100);
        });


        //TPH
        modelBuilder.Entity<TphProduct>()
            .HasDiscriminator<string>("ProductType") // discriminator column
            .HasValue<TphBook>("Book")
            .HasValue<TphElectronic>("Electronic");

        //TPT
        // Map each entity to its own table
        modelBuilder.Entity<TptProduct>().ToTable("Products");
        modelBuilder.Entity<TptBook>().ToTable("Books");
        modelBuilder.Entity<TptElectronic>().ToTable("Electronics");
    }
}
