using DotNetTraining.Common.Domains.Entities;
using Dapper.Contrib.Extensions;

namespace DotNetTraining.Entities
{
    [Table("products")]
    public class Product : SystemLogEntity<Guid>
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
    }
}
