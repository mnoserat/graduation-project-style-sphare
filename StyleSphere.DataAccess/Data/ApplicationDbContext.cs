using StyleSphere.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace StyleSphere.DataAcess.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<ShoppingCart> ShoppingCarts { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<OrderHeader> OrderHeaders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Company>().HasData(
                new Company
                {
                    Id = 1,
                    Name = "Tech Solution",
                    StreetAddress = "123 Tech St",
                    City = "Tech City",
                    PostalCode = "12121",
                    State = "IL",
                    PhoneNumber = "6669990000"
                },
                new Company
                {
                    Id = 2,
                    Name = "Vivid Books",
                    StreetAddress = "999 Vid St",
                    City = "Vid City",
                    PostalCode = "66666",
                    State = "IL",
                    PhoneNumber = "7779990000"
                },
                new Company
                {
                    Id = 3,
                    Name = "Readers Club",
                    StreetAddress = "999 Main St",
                    City = "Lala Land",
                    PostalCode = "99999",
                    State = "NY",
                    PhoneNumber = "1113335555"
                },
                new Company
                {
                    Id = 4,
                    Name = "Fashion Hub",
                    StreetAddress = "456 Style Ave",
                    City = "Fashion City",
                    PostalCode = "54321",
                    State = "CA",
                    PhoneNumber = "2224446666"
                },
                new Company
                {
                    Id = 5,
                    Name = "Gadget World",
                    StreetAddress = "789 Tech Blvd",
                    City = "Innovate Town",
                    PostalCode = "67890",
                    State = "TX",
                    PhoneNumber = "3335557777"
                }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Women's Wear", DisplayOrder = 1 },
                new Category { Id = 2, Name = "Men's Wear", DisplayOrder = 2 },
                new Category { Id = 3, Name = "Kids' Wear", DisplayOrder = 3 },
                new Category { Id = 4, Name = "Unisex", DisplayOrder = 4 },
                new Category { Id = 5, Name = "Accessories", DisplayOrder = 5 },
                new Category { Id = 6, Name = "Footwear", DisplayOrder = 6 }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Title = "Elegant Summer Dress",
                    Description = "A light and comfortable summer dress with vibrant colors.",
                    Price = 90,
                    CategoryId = 1
                },
                new Product
                {
                    Id = 2,
                    Title = "Classic Men's Suit",
                    Description = "A timeless classic suit perfect for formal occasions.",
                    Price = 150,
                    CategoryId = 2
                },
                new Product
                {
                    Id = 3,
                    Title = "Kids' Playful T-shirt",
                    Description = "A fun and colorful t-shirt designed for active kids.",
                    Price = 25,
                    CategoryId = 3
                },
                new Product
                {
                    Id = 4,
                    Title = "Stylish Unisex Hoodie",
                    Description = "A trendy hoodie suitable for both men and women.",
                    Price = 60,
                    CategoryId = 4
                },
                new Product
                {
                    Id = 5,
                    Title = "Leather Handbag",
                    Description = "A high-quality leather handbag with ample space.",
                    Price = 120,
                    CategoryId = 5
                },
                new Product
                {
                    Id = 6,
                    Title = "Comfortable Running Shoes",
                    Description = "Lightweight and durable running shoes for everyday use.",
                    Price = 80,
                    CategoryId = 6
                }
            );
        }
    }
}
