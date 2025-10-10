using Dapper.Contrib.Extensions;
using DotNetTraining.Common.Domains.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DotNetTraining.Entities
{
    [Dapper.Contrib.Extensions.Table("users")]
    public class User : SystemLogEntity<Guid>
    {
        [Required, MaxLength(50)]
        public string Name { get; set; }
        [Required, MaxLength(100),EmailAddress]
        public required string Email { get; set; }
        [Required]
        public required string PasswordHash { get; set; }
        [Write(false)]
        public List<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}
