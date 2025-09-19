using Common.Repositories;
using DotNetTraining.Entities;
using System.Data;

namespace DotNetTraining.Repositories;

public class UserRepository(IDbConnection connection) : SimpleCrudRepository<User, Guid>(connection)
{
    internal async Task<int> DeleteAsync(Guid id)
    {
        throw new NotImplementedException();
    }
}
