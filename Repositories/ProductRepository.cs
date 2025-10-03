using Common.Repositories;
using Dapper;
using DotNetTraining.Entities;
using System.Data;

namespace DotNetTraining.Repositories
{
        public class ProductRepository : SimpleCrudRepository<Product, Guid>
        {
            public ProductRepository(IDbConnection connection) : base(connection) { }

            public async Task<Product?> GetProductWithCategoryAsync(Guid id)
            {
                var sql = @"
                SELECT p.*, c.*
                FROM products p
                LEFT JOIN categories c ON p.CategoryId = c.Id
                WHERE p.Id = @Id";
                var result = await _connection.QueryAsync<Product, Category, Product>(
                    sql,
                    (product, category) =>
                    {
                        product.Category = category;
                        return product;
                    },
                    new { Id = id },
                    splitOn: "Id");
                return result.FirstOrDefault();
            }
        }
}
