using Common.Repositories;
using Dapper;
using Dapper.Contrib.Extensions;
using DotNetTraining.Entities;
using System.Data;

namespace DotNetTraining.Repositories;

public class UserRepository : SimpleCrudRepository<User, Guid>
{
    public UserRepository(IDbConnection connection) : base(connection) { }

    public async Task<User?> GetUserWithRolesAsync(Guid id)
    {
        var sql = @"
                SELECT u.*, r.*
                FROM users u
                LEFT JOIN user_roles ur ON u.Id = ur.UserId
                LEFT JOIN roles r ON ur.RoleId = r.Id
                WHERE u.Id = @Id";
        var userDict = new Dictionary<Guid, User>();
        await _connection.QueryAsync<User, Role, User>(
            sql,
            (user, role) =>
            {
                if (!userDict.TryGetValue(user.Id, out var existingUser))
                {
                    existingUser = user;
                    existingUser.UserRoles = new List<UserRole>();
                    userDict.Add(user.Id, existingUser);
                }
                if (role != null)
                    existingUser.UserRoles.Add(new UserRole { RoleId = role.Id, Role = role });
                return existingUser;
            },
            new { Id = id },
            splitOn: "Id");
        return userDict.Values.FirstOrDefault();
    }
}

