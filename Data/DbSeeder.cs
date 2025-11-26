using DropshippingAPI.Models;

namespace DropshippingAPI.Data
{
    public static class DbSeeder
    {
        public static void SeedData(AppDbContext context)
        {
            if (context.Suppliers.Any())
                return; // Database already seeded

            // Seed Suppliers
            var suppliers = new List<Supplier>
            {
                new Supplier
                {
                    Id = 1,
                    Name = "TechWorld Suppliers",
                    Email = "contact@techworld.com",
                    Phone = "+1-555-0100",
                    Address = "123 Tech Street, Silicon Valley, CA",
                    Rating = 4.5
                },
                new Supplier
                {
                    Id = 2,
                    Name = "Fashion Hub Inc",
                    Email = "info@fashionhub.com",
                    Phone = "+1-555-0200",
                    Address = "456 Fashion Ave, New York, NY",
                    Rating = 4.8
                }
            };
            context.Suppliers.AddRange(suppliers);
            context.SaveChanges();

            // Seed Products
            var products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Wireless Bluetooth Headphones",
                    Description = "Premium noise-cancelling headphones",
                    Price = 79.99M,
                    Cost = 45.00M,
                    StockQuantity = 100,
                    ImageUrl = "https://via.placeholder.com/300x300?text=Headphones",
                    Category = "Electronics",
                    SupplierId = 1,
                    CreatedAt = DateTime.Now
                },
                new Product
                {
                    Id = 2,
                    Name = "Smart Watch Pro",
                    Description = "Fitness tracking smart watch",
                    Price = 199.99M,
                    Cost = 120.00M,
                    StockQuantity = 50,
                    ImageUrl = "https://via.placeholder.com/300x300?text=SmartWatch",
                    Category = "Electronics",
                    SupplierId = 1,
                    CreatedAt = DateTime.Now
                },
                new Product
                {
                    Id = 3,
                    Name = "Designer Sunglasses",
                    Description = "UV protection stylish sunglasses",
                    Price = 129.99M,
                    Cost = 65.00M,
                    StockQuantity = 75,
                    ImageUrl = "https://via.placeholder.com/300x300?text=Sunglasses",
                    Category = "Fashion",
                    SupplierId = 2,
                    CreatedAt = DateTime.Now
                }
            };
            context.Products.AddRange(products);
            context.SaveChanges();

            // Seed Customers
            var customers = new List<Customer>
            {
                new Customer
                {
                    Id = 1,
                    FirstName = "John",
                    LastName = "Doe",
                    Email = "john.doe@email.com",
                    Phone = "+1-555-1000",
                    ShippingAddress = "789 Main St, Anytown, USA",
                    RegisteredAt = DateTime.Now.AddMonths(-3)
                },
                new Customer
                {
                    Id = 2,
                    FirstName = "Jane",
                    LastName = "Smith",
                    Email = "jane.smith@email.com",
                    Phone = "+1-555-2000",
                    ShippingAddress = "321 Oak Ave, Another City, USA",
                    RegisteredAt = DateTime.Now.AddMonths(-1)
                }
            };
            context.Customers.AddRange(customers);
            context.SaveChanges();
        }
    }
}