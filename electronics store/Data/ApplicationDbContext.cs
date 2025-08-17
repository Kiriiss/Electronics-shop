using electronics_store.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace electronics_store.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }

        public DbSet<Increments> Increments { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Basket> Baskeds {  get; set; }
        public DbSet<BasketItem> BasketItems { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>()
                .HasOne(c => c.Category)
                .WithMany(p => p.products);

            modelBuilder.Entity<Category>()
                .HasMany(p => p.products)
                .WithOne(p => p.Category)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Basket>()
                .HasMany(b => b.BasketItems)
                .WithOne(b => b.Basket)
                .HasForeignKey(b => b.BasketId);


            modelBuilder.Entity<BasketItem>()
               .HasOne(bi=>bi.Product)
               .WithMany()
               .HasForeignKey(bi => bi.ProductId);

            modelBuilder.Entity<BasketItem>()
                .HasKey(bi => new { bi.BaskedItemId, bi.BasketId });

            modelBuilder.Entity<BasketItem>()
                .HasOne(bi => bi.Basket)
                .WithMany(b => b.BasketItems)
                .HasForeignKey(bi => bi.BasketId);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Basket)
                .WithOne(b => b.User)
                .HasForeignKey<Basket>(u => u.UserId)
                .IsRequired(false);

            modelBuilder.Entity<Basket>()
                .HasOne(u => u.User)
                .WithOne(b => b.Basket)
                .HasForeignKey<User>(u => u.BasketId)
                .IsRequired(false);

        }
    }
}
