using Domain.Entities;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Specification;

namespace Task_Marketplace.Infrastructure.Specification.Specifications.Filter;

public class PriceFilterStrategy : IFilterStrategy
{
    public IQueryable<ProjectTask> Apply(
        IQueryable<ProjectTask> query,
        SearchTasksQuery searchTerm)
    {
        if (searchTerm.Price is null ||
            (!searchTerm.Price.Min.HasValue && !searchTerm.Price.Max.HasValue))
        {
            return query;
        }

        return query.Where(new PriceSpecification(
            searchTerm.Price.Min,
            searchTerm.Price.Max
        ).ToExpression());
    }
}
