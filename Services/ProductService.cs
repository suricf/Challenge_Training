using DotNetTraining.Entities;
using DotNetTraining.Repositories;

namespace DotNetTraining.Services
{
    public class ProductService
    {
        private readonly ProductRepository _repo;

        public ProductService(ProductRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Product>> GetAllAsync(int page = 1, int pageSize = 10)
        {
            return await _repo.GetAllAsync(page, pageSize);
        }

        public async Task<Product?> GetByIdAsync(Guid id)
        {
            return await _repo.GetProductWithCategoryAsync(id);
        }

        public async Task<Product> CreateAsync(Product product)
        {   

            product.Id = Guid.NewGuid();
            await _repo.CreateAsync(product);
            return product;
        }

        public async Task<Product?> UpdateAsync(Guid id, Product product)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
                return null;
            product.Id = id;
            product.CreatedAt = existing.CreatedAt;
            product.UpdatedAt = DateTime.Now;
            await _repo.UpdateAsync(product);
            return product;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var rows = await _repo.DeleteAsync(id);
            return rows > 0;
        }
    }

}