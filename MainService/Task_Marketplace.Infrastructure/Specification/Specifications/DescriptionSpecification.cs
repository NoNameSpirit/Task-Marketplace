using Domain.Entities;
using System.Linq.Expressions;
using Task_Marketplace.Infrastructure.Specification.BaseSpecifications;

namespace Task_Marketplace.Infrastructure.Specification.Specifications;

public class DescriptionSpecification(
    string seachQuery) : Specification<ProjectTask>
{
    public override Expression<Func<ProjectTask, bool>> ToExpression()
    {
        return (ProjectTask task) => task.Description.Contains(seachQuery);
    }
}