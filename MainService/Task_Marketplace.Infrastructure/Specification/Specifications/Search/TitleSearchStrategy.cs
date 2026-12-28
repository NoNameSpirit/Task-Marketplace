using Domain.Entities;

namespace Task_Marketplace.Infrastructure.Specification.Specifications.Search;

public class TitleSearchStrategy : ISearchStrategy
{
    public IQueryable<ProjectTask> Apply(
        IQueryable<ProjectTask> query,
        string searchQuery)
    {
        return query.Where(new TitleSpecification(searchQuery)
            .ToExpression());
    }
}