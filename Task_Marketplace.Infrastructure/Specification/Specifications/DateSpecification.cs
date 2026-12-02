using Domain.Entities;
using System.Linq.Expressions;
using Task_Marketplace.Infrastructure.Specification.BaseSpecifications;

namespace Task_Marketplace.Infrastructure.Specification.Specifications;

public class DateSpecification(
    DateTimeOffset? from = null,
    DateTimeOffset? to = null) : Specification<ProjectTask>
{
    public override Expression<Func<ProjectTask, bool>> ToExpression()
    {
        return task =>
            (!from.HasValue || task.StartsAt >= from.Value) && (!to.HasValue || task.EndsAt <= to.Value);
    }
}