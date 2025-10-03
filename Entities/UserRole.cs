using Dapper.Contrib.Extensions;

namespace DotNetTraining.Entities
{
    [Table("user_roles")]
    public class UserRole
    {
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
        [Write(false)]
        public User? User { get; set; }
        [Write(false)]
        public Role? Role { get; set; }
    }
}
