using Domain.Entities;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Specification;

namespace Task_Marketplace.Infrastructure.Specification.Specifications.Filter;

public class DateFilterStrategy : IFilterStrategy
{
    public IQueryable<ProjectTask> Apply(
        IQueryable<ProjectTask> query,
        SearchTasksQuery searchTerm)
    {
        if (searchTerm.Date is null
            || (!searchTerm.Date.From.HasValue && !searchTerm.Date.To.HasValue))
        {
            return query;
        }

        return query.Where(new DateSpecification(
            searchTerm.Date.From,
            searchTerm.Date.To
        ).ToExpression());
    }
}