using Domain.Entities;

namespace Task_Marketplace.Infrastructure.Specification.Specifications.Search;

public class DescriptionSearchStrategy : ISearchStrategy
{
    public IQueryable<ProjectTask> Apply(
        IQueryable<ProjectTask> query,
        string searchQuery)
    {
        return query.Where(new DescriptionSpecification(searchQuery)
            .ToExpression());
    }
}