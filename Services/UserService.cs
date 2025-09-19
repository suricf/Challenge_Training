using DotNetTraining.Entities;
using DotNetTraining.Repositories;

namespace DotNetTraining.Services
{
    public class UserService(UserRepository repo)
    {
        public Task<IEnumerable<User>> GetAllAsync() => repo.GetAllAsync();
        public Task<User?> GetByIdAsync(Guid id) => repo.GetByIdAsync(id);

        public async Task<User> CreateAsync(User user)
        {
            await repo.CreateAsync(user);
            return user;
        }

        public async Task<User?> UpdateAsync(Guid id, User user)
        {
            user.Id = id;
            await repo.UpdateAsync(user);
            return user;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var rows = await repo.DeleteAsync(id);
            return rows > 0;
        }
    }
}
