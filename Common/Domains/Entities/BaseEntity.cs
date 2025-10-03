using Dapper.Contrib.Extensions;

namespace DotNetTraining.Common.Domains.Entities
{
    public abstract class BaseEntity<T>
    {
        [ExplicitKey]
        public virtual T Id { get; set; }

    }
}
