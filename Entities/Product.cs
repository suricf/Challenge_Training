
//using Dapper.Contrib.Extensions;
using Dapper.Contrib.Extensions;
using DotNetTraining.Common.Domains.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace DotNetTraining.Entities
{
    [Dapper.Contrib.Extensions.Table("products")]
    public class Product : SystemLogEntity<Guid>
    {
        [Required, MaxLength(100)]
        public required string Name { get; set; }
        public decimal Price { get; set; }
        [MaxLength(500)]
        public string? Description { get; set; }
        public Guid CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        [Write(false)]
        public Category? Category { get; set; }
    }
}
