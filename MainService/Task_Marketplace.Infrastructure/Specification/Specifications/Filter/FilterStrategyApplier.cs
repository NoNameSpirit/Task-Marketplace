using Domain.Entities;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Specification;

namespace Task_Marketplace.Infrastructure.Specification.Specifications.Filter;

public class FilterStrategyApplier(
    IEnumerable<IFilterStrategy> strategies)
{
    public IQueryable<ProjectTask> Apply(
        IQueryable<ProjectTask> query,
        SearchTasksQuery searchTerm)
    {
        foreach (var strategy in strategies)
        {
            query = strategy.Apply(query, searchTerm);
        }

        return query;
    }
}