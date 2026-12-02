using Domain.Entities;
using Task_Marketplace.Infrastructure.Specification.Specifications.Filter;
using Task_Marketplace.Infrastructure.Specification.Specifications.Search;
using Task_Marketplace.Infrastructure.Specification.Specifications.Sort;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Specification;

namespace Task_Marketplace.Infrastructure.Specification.Specifications;

public class ProjectTaskSpecification(
    SearchStrategyApplier searchStrategyApplier,
    FilterStrategyApplier filterStrategyApplier,
    SortStrategyApplier sortStrategyApplier)
{
    public IQueryable<ProjectTask> Apply(
        IQueryable<ProjectTask> query,
        SearchTasksQuery searchTerm)
    {
        query = searchStrategyApplier.Apply(query, searchTerm);
        query = filterStrategyApplier.Apply(query, searchTerm);
        query = sortStrategyApplier.Apply(query, searchTerm);

        return query;
    }
}
