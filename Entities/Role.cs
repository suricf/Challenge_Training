using Dapper.Contrib.Extensions;
using DotNetTraining.Common.Domains.Entities;
using System.ComponentModel.DataAnnotations;

namespace DotNetTraining.Entities
{
    [Table("roles")]
    public class Role : SystemLogEntity<Guid>
    {
        [Required, MaxLength(50)]
        public required string Name { get; set; }
    }
}
