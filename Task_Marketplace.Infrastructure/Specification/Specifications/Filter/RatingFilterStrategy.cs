using Domain.Entities;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Specification;

namespace Task_Marketplace.Infrastructure.Specification.Specifications.Filter;

public class RatingFilterStrategy : IFilterStrategy
{
    public IQueryable<ProjectTask> Apply(
        IQueryable<ProjectTask> query,
        SearchTasksQuery searchTerm)
    {
        if (searchTerm.ProjectRating is null)
        {
            return query;
        }

        query = query.Where(new RatingSpecification(searchTerm.ProjectRating.Value)
            .ToExpression());

        return query;
    }
}