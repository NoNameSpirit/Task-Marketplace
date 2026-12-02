using Domain.Entities;

namespace Task_Marketplace.Infrastructure.Specification.Specifications.Search;

public interface ISearchStrategy
{
    IQueryable<ProjectTask> Apply(
        IQueryable<ProjectTask> query,
        string searchQuery);
}