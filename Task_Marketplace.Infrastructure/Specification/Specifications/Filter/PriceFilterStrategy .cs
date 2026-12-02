using Domain.Entities;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Specification;

namespace Task_Marketplace.Infrastructure.Specification.Specifications.Filter;

public class PriceFilterStrategy : IFilterStrategy
{
    public IQueryable<ProjectTask> Apply(
        IQueryable<ProjectTask> query,
        SearchTasksQuery searchTerm)
    {
        if (searchTerm.Price is null)
        {
            return query;
        }

        query = query.Where(new PriceSpecification(
            searchTerm.Price.Min ?? decimal.MinValue,
            searchTerm.Price.Max ?? decimal.MaxValue
        ).ToExpression());

        return query;
    }
}
