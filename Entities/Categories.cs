using Dapper.Contrib.Extensions;
using DotNetTraining.Common.Domains.Entities;
using System.ComponentModel.DataAnnotations;

namespace DotNetTraining.Entities
{
    [Table("categories")]
    public class Category : SystemLogEntity<Guid>
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }
    }
}
