using Domain.Entities;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Specification;
using Task_Marketplace.Shared.Enums;

namespace Task_Marketplace.Infrastructure.Specification.Specifications.Search;

public class SearchStrategyApplier(
    IEnumerable<ISearchStrategy> strategies)
{
    private readonly Dictionary<TaskField, ISearchStrategy> _strategies = new()
    {
        [TaskField.Title] = strategies.OfType<TitleSearchStrategy>().First(),
        [TaskField.Description] = strategies.OfType<DescriptionSearchStrategy>().First()
    };

    public IQueryable<ProjectTask> Apply(
        IQueryable<ProjectTask> query,
        SearchTasksQuery searchTerm)
    {
        if (searchTerm.SearchQuery is null)
        {
            return query;
        }

        query = _strategies[searchTerm.SearchBy].Apply(
            query,
            searchTerm.SearchQuery);

        return query;
    }
}