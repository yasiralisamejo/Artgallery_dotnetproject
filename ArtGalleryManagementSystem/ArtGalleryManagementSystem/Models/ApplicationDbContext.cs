using ArtGalleryManagementSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace ArtGalleryManagementSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Artwork> Artworks { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<PaymentTransaction> PaymentTransactions { get; set; }
       
         
         





        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }



        public DbSet<ShippingInfo> ShippingInfos { get; set; }
         


    



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Artwork price column precision
            modelBuilder.Entity<Artwork>()
                .Property(a => a.Price)
                .HasColumnType("decimal(18,2)");

            // Seed default categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Painting", CreatedAt = DateTime.Now },
                new Category { Id = 2, Name = "Sculpture", CreatedAt = DateTime.Now },
                new Category { Id = 3, Name = "Calligraphy", CreatedAt = DateTime.Now },
                new Category { Id = 4, Name = "Drawing (Animals)", CreatedAt = DateTime.Now },
                new Category { Id = 5, Name = "Photography", CreatedAt = DateTime.Now },
                new Category { Id = 6, Name = "Abstract Arts", CreatedAt = DateTime.Now },
                new Category { Id = 7, Name = "Oil Paintings", CreatedAt = DateTime.Now },
                new Category { Id = 8, Name = "Landscapes", CreatedAt = DateTime.Now },
                new Category { Id = 9, Name = "Large Work", CreatedAt = DateTime.Now },
                new Category { Id = 10, Name = "Acrylic Painting", CreatedAt = DateTime.Now },
                new Category { Id = 11, Name = "Curated Collection", CreatedAt = DateTime.Now },
                new Category { Id = 12, Name = "Modern Art", CreatedAt = DateTime.Now },
                new Category { Id = 13, Name = "Captured Art", CreatedAt = DateTime.Now },
                new Category { Id = 14, Name = "Summer", CreatedAt = DateTime.Now }
            );
        }
    }
}
