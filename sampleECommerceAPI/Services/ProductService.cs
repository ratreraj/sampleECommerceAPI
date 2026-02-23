using sampleECommerceAPI.Models;
using sampleECommerceAPI.Repositories;

namespace sampleECommerceAPI.Services
{
    public class ProductService
    {
        public IEnumerable<Product> GetAll() => InMemoryStore.Products;

        public Product? GetById(Guid id) =>
            InMemoryStore.Products.FirstOrDefault(p => p.Id == id);

        public Product Create(Product product)
        {
            InMemoryStore.Products.Add(product);
            return product;
        }

        public bool Update(Guid id, Product updated)
        {
            var existing = GetById(id);
            if (existing == null) return false;

            existing.Name = updated.Name;
            existing.Description = updated.Description;
            existing.Price = updated.Price;
            existing.Stock = updated.Stock;
            existing.CategoryId = updated.CategoryId;

            return true;
        }

        public bool Delete(Guid id)
        {
            var product = GetById(id);
            if (product == null) return false;

            InMemoryStore.Products.Remove(product);
            return true;
        }
    }
}
