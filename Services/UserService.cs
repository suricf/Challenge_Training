using DotNetTraining.Entities;
using DotNetTraining.Repositories;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crypto.Generators;

namespace DotNetTraining.Services
{

    public class UserService
    {
        private readonly UserRepository _repo;

        public UserService(UserRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<User>> GetAllAsync(int page = 1, int pageSize = 10)
        {
            return await _repo.GetAllAsync(page, pageSize);
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _repo.GetUserWithRolesAsync(id);
        }

        public async Task<User> CreateAsync(User user)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(user.Name) || string.IsNullOrWhiteSpace(user.Email) || string.IsNullOrWhiteSpace(user.PasswordHash))
                    throw new ArgumentException("Name, Email và PasswordHash là bắt buộc.");

                var existingUserByEmail = await _repo.GetOneByConditionAsync<User>(
                    "SELECT * FROM users WHERE Email = @Email", new { Email = user.Email });
                if (existingUserByEmail != null)
                    throw new InvalidOperationException("Email đã tồn tại. ");

                var existingUserByName = await _repo.GetOneByConditionAsync<User>(
                    "SELECT * FROM users WHERE Name = @Name", new { Name = user.Name });
                if (existingUserByName != null)
                    throw new InvalidOperationException("Tên đã tồn tại.");

                user.Id = Guid.NewGuid();
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash ?? throw new ArgumentNullException("PasswordHash không được null."));
                await _repo.CreateAsync(user);
                return user;
            }
            catch (MySqlException ex)
            {
                if (ex.Message.Contains("idx_users_email"))
                    throw new InvalidOperationException("Email đã tồn tại.");
                if (ex.Message.Contains("idx_users_name"))
                    throw new InvalidOperationException("Tên đã tồn tại.");
                throw new InvalidOperationException("Lỗi cơ sở dữ liệu: " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Lỗi khi tạo người dùng: " + ex.Message);
            }

        }

        public async Task<User?> UpdateAsync(Guid id, User user)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
                return null;
            user.Id = id;
            user.CreatedAt = existing.CreatedAt;
            user.UpdatedAt = DateTime.Now;
            if (!string.IsNullOrEmpty(user.PasswordHash))
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);
            await _repo.UpdateAsync(user);
            return user;
        }
        public async Task AddRoleToUserAsync(Guid userId, Guid roleId)
        {
            try
            {
                // Kiểm tra user và role có tồn tại
                var user = await _repo.GetByIdAsync(userId);
                if (user == null)
                    throw new InvalidOperationException("Người dùng không tồn tại.");

                var role = await _repo.GetOneByConditionAsync<Role>(
                    "SELECT * FROM roles WHERE Id = @Id", new { Id = roleId });
                if (role == null)
                    throw new InvalidOperationException("Vai trò không tồn tại.");

                // Kiểm tra xem user đã có role này chưa
                var existingUserRole = await _repo.GetOneByConditionAsync<UserRole>(
                    "SELECT * FROM user_roles WHERE UserId = @UserId AND RoleId = @RoleId",
                    new { UserId = userId, RoleId = roleId });
                if (existingUserRole != null)
                    throw new InvalidOperationException("Người dùng đã có vai trò này.");

                // Thêm vào bảng user_roles
                await _repo.ExecuteAsync(
                    "INSERT INTO user_roles (UserId, RoleId) VALUES (@UserId, @RoleId)",
                    new { UserId = userId, RoleId = roleId });
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                throw new InvalidOperationException("Người dùng đã có vai trò này.");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Lỗi khi gán vai trò: " + ex.Message, ex);
            }
        }
    
        public async Task<bool> DeleteAsync(Guid id)
        {
            var rows = await _repo.DeleteAsync(id);
            return rows > 0;
        }
    }
}
