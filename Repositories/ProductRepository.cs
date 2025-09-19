using Common.Repositories;
using DotNetTraining.Entities;
using System.Data;

namespace DotNetTraining.Repositories
{
    public class ProductRepository(IDbConnection connection) : SimpleCrudRepository<Product, Guid>(connection)
    {
        internal int Delete(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
