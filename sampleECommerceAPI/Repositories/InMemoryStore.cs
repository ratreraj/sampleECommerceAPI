using sampleECommerceAPI.Models;

namespace sampleECommerceAPI.Repositories
{
    public class InMemoryStore
    {
        public static List<Product> Products = new();
        public static List<Category> Categories = new();
        public static List<Order> Orders = new();

        static InMemoryStore()
        {
            SeedData();
        }

        private static void SeedData()
        {
            // Categories
            var electronics = new Category { Name = "Electronics" };
            var fashion = new Category { Name = "Fashion" };
            var books = new Category { Name = "Books" };

            Categories.AddRange(new[] { electronics, fashion, books });

            // Products
            Products.AddRange(new List<Product>
        {
            new Product { Name = "iPhone 15", Description="Apple smartphone", Price=79900, Stock=10, CategoryId=electronics.Id },
            new Product { Name = "Samsung Galaxy S24", Description="Samsung flagship", Price=69900, Stock=8, CategoryId=electronics.Id },
            new Product { Name = "Sony Headphones", Description="Noise cancelling", Price=19999, Stock=15, CategoryId=electronics.Id },
            new Product { Name = "Dell Laptop", Description="Core i7 16GB RAM", Price=95000, Stock=5, CategoryId=electronics.Id },
            new Product { Name = "Smart Watch", Description="Fitness tracking", Price=14999, Stock=20, CategoryId=electronics.Id },

            new Product { Name = "Men T-Shirt", Description="Cotton casual", Price=999, Stock=50, CategoryId=fashion.Id },
            new Product { Name = "Women Dress", Description="Summer collection", Price=2499, Stock=30, CategoryId=fashion.Id },
            new Product { Name = "Running Shoes", Description="Comfort sports", Price=3999, Stock=25, CategoryId=fashion.Id },
            new Product { Name = "Leather Jacket", Description="Premium quality", Price=6999, Stock=12, CategoryId=fashion.Id },
            new Product { Name = "Jeans", Description="Slim fit", Price=1999, Stock=40, CategoryId=fashion.Id },

            new Product { Name = "Clean Code", Description="Robert C. Martin", Price=499, Stock=100, CategoryId=books.Id },
            new Product { Name = "Design Patterns", Description="Gang of Four", Price=599, Stock=80, CategoryId=books.Id },
            new Product { Name = "Atomic Habits", Description="Self improvement", Price=399, Stock=60, CategoryId=books.Id },
            new Product { Name = "The Pragmatic Programmer", Description="Software development", Price=699, Stock=45, CategoryId=books.Id },
            new Product { Name = "Deep Work", Description="Productivity guide", Price=349, Stock=70, CategoryId=books.Id }
        });

            // Sample Order
            var firstProduct = Products.First();

            Orders.Add(new Order
            {
                Items = new List<CartItem>
            {
                new CartItem { ProductId = firstProduct.Id, Quantity = 1 }
            },
                TotalAmount = firstProduct.Price,
                CreatedAt = DateTime.UtcNow
            });
        }
    }
}
