using Domain.Entities;
using System.Linq.Expressions;
using Task_Marketplace.Infrastructure.Specification.BaseSpecifications;

namespace Task_Marketplace.Infrastructure.Specification.Specifications;

public class PriceSpecification(
    decimal min = decimal.MinValue,
    decimal max = decimal.MaxValue) : Specification<ProjectTask>
{
    public override Expression<Func<ProjectTask, bool>> ToExpression()
    {
        return (ProjectTask task) => task.Price >= min && task.Price < max;
    }
}
