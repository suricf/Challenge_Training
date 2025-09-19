using Dapper.Contrib.Extensions;
using DotNetTraining.Common.Domains.Entities;

namespace DotNetTraining.Entities
{
    [Table("Users")]
    public class User : SystemLogEntity<Guid>
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }


    }
}
