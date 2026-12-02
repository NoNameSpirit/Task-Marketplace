using Domain.Entities;
using System.Linq.Expressions;
using Task_Marketplace.Infrastructure.Specification.BaseSpecifications;

namespace Task_Marketplace.Infrastructure.Specification.Specifications;

public class DateSpecification : Specification<ProjectTask>
{
    private readonly DateTimeOffset _from;
    private readonly DateTimeOffset _to;

    public DateSpecification(DateTimeOffset? from = null, DateTimeOffset? to = null)
    {
        _from = from ?? DateTimeOffset.MinValue;
        _to = to ?? DateTimeOffset.MaxValue;
    }

    public override Expression<Func<ProjectTask, bool>> ToExpression()
    {
        return (ProjectTask task) => task.StartsAt >= _from && task.EndsAt <= _to;
    }
}
