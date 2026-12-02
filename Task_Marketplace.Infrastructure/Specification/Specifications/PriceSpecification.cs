using Domain.Entities;
using System.Linq.Expressions;
using Task_Marketplace.Infrastructure.Specification.BaseSpecifications;

namespace Task_Marketplace.Infrastructure.Specification.Specifications;

public class PriceSpecification(
    decimal? min = null,
    decimal? max = null) : Specification<ProjectTask>
{
    public override Expression<Func<ProjectTask, bool>> ToExpression()
    {
        return task =>
            (!min.HasValue || task.Price >= min.Value) &&
            (!max.HasValue || task.Price <= max.Value);
    }
}
