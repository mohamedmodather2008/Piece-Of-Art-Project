using Microsoft.EntityFrameworkCore;

namespace Piece_Of_Art.models
{
    public class AppDbContxt : DbContext
    {
        public AppDbContxt(DbContextOptions <AppDbContxt> options) : base(options)
        {
        }

      public DbSet<Customer> customers { get; set; }
        public DbSet<ArtPice> artPice { get; set; }
        public DbSet<LoyaltyCard> loyaltyCards { get; set; }
            public DbSet<Category> categories { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>().HasMany(c => c.ArtPieces).WithOne(z => z.Customer).HasForeignKey(v => v.CustomerId);
            modelBuilder.Entity<Customer>().HasOne(c => c.LoyaltyCard).WithOne(b => b.Customer).HasForeignKey<LoyaltyCard>(z => z.CustomerId);
            modelBuilder.Entity<Category>().HasMany(v => v.ArtPieces).WithMany(a => a.Categories);
            modelBuilder.Entity<ArtPice>().HasData(
              new ArtPice
              {
                 Id = 1,
                 Title = "Sunset Painting",
                 Description = "A beautiful sunset over the desert.",
                 Price = 1200.50m,  
                  CustomerId = 1
              },
               new ArtPice
               {
                 Id = 2,
                 Title = "Modern Sculpture",
                 Description = "Abstract metal sculpture.",
                 Price = 850.00m, 
                 CustomerId = 1
               }
            );

            modelBuilder.Entity<Customer>().HasData(
                new Customer
                {
                    Id = 1,
                    Name = "Ahmed Ali",
                    Email = "ahmed.ali@example.com",
                    Phone = "0501234567"
                },
                new Customer
                {
                    Id = 2,
                    Name = "Sara Hassan",
                    Email = "sara.hassan@example.com",
                    Phone = "0559876543"
                }
            );
        }
    }

}
