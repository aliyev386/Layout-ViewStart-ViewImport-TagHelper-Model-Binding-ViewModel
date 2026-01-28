using WebApplication1.Models;

namespace WebApplication1.Helpers;
public static class ProductHelper
{
       public static List<Product> Products = new List<Product>
        {
           new Product { Id = Guid.NewGuid(), Name = "Laptop Pro 15", Price = 2500m, Category = "Electronics" },
            new Product { Id = Guid.NewGuid(), Name = "Wireless Mouse", Price = 35m, Category = "Electronics" },
            new Product { Id = Guid.NewGuid(), Name = "Mechanical Keyboard", Price = 120m, Category = "Electronics" },
            new Product { Id = Guid.NewGuid(), Name = "Gaming Monitor", Price = 420m, Category = "Electronics" },
            new Product { Id = Guid.NewGuid(), Name = "USB-C Hub", Price = 60m, Category = "Accessories" },
            new Product { Id = Guid.NewGuid(), Name = "Office Chair", Price = 310m, Category = "Furniture" },
            new Product { Id = Guid.NewGuid(), Name = "Wooden Desk", Price = 540m, Category = "Furniture" },
            new Product { Id = Guid.NewGuid(), Name = "Bookshelf", Price = 180m, Category = "Furniture" },
            new Product { Id = Guid.NewGuid(), Name = "Running Shoes", Price = 95m, Category = "Sports" },
            new Product { Id = Guid.NewGuid(), Name = "Fitness Tracker", Price = 150m, Category = "Sports" },
            new Product { Id = Guid.NewGuid(), Name = "Yoga Mat", Price = 40m, Category = "Sports" },
            new Product { Id = Guid.NewGuid(), Name = "Smartphone X", Price = 999m, Category = "Electronics" },
            new Product { Id = Guid.NewGuid(), Name = "Tablet Air", Price = 650m, Category = "Electronics" },
            new Product { Id = Guid.NewGuid(), Name = "Coffee Maker", Price = 130m, Category = "Home Appliances" },
            new Product { Id = Guid.NewGuid(), Name = "Electric Kettle", Price = 55m, Category = "Home Appliances" },
            new Product { Id = Guid.NewGuid(), Name = "Blender", Price = 90m, Category = "Home Appliances" },
            new Product { Id = Guid.NewGuid(), Name = "Backpack", Price = 70m, Category = "Accessories" },
            new Product { Id = Guid.NewGuid(), Name = "Leather Wallet", Price = 45m, Category = "Accessories" },
            new Product { Id = Guid.NewGuid(), Name = "Sunglasses", Price = 85m, Category = "Accessories" },
            new Product { Id = Guid.NewGuid(), Name = "Wrist Watch", Price = 220m, Category = "Accessories" }
        };

    public static List<Product> GetProducts()
    {
        return Products;
    }

}
