using Domain.Entities;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Specification;

namespace Task_Marketplace.Infrastructure.Specification.Specifications.Filter;

public class StatusFilterStrategy : IFilterStrategy
{
    public IQueryable<ProjectTask> Apply(
        IQueryable<ProjectTask> query,
        SearchTasksQuery searchTerm)
    {
        if (searchTerm.Status is null)
            return query;

        query = query.Where(new StatusSpecification(searchTerm.Status.Value)
            .ToExpression());

        return query;
    }
}
