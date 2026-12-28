using Domain.Entities;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Specification;
using Task_Marketplace.Shared.Enums;

namespace Task_Marketplace.Infrastructure.Specification.Specifications.Sort;

public class SortStrategyApplier(IEnumerable<ISortStrategy> strategies)
{
    private readonly Dictionary<TaskField, ISortStrategy> _strategies = new()
    {
        [TaskField.Price] = strategies.OfType<PriceSortStrategy>().First(),
        [TaskField.StartsAt] = strategies.OfType<StartsAtSortStrategy>().First(),
        [TaskField.EndsAt] = strategies.OfType<EndsAtSortStrategy>().First()
    };

    public IQueryable<ProjectTask> Apply(
        IQueryable<ProjectTask> query,
        SearchTasksQuery searchTerm)
    {
        if (searchTerm.SortBy is null)
        {
            return query;
        }

        query = _strategies[searchTerm.SortBy.Value].Apply(
            query,
            searchTerm.SortDirection ?? SortDirection.Ascending);

        return query;
    }
}