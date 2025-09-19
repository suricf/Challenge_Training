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

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<Product?> GetByIdAsync(Guid id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<Product> CreateAsync(Product product)
        {
            await _repo.CreateAsync(product);
            return product;
        }

        public async Task<Product?> UpdateAsync(Guid id, Product product)
        {
            product.Id = id;
            await _repo.UpdateAsync(product);
            return product;
        }

        public bool Delete(Guid id)
        {
            var rows = _repo.Delete(id);
            return rows > 0;
        }
    }
}