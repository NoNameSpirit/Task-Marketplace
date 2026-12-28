using Domain.Entities;
using Task_Marketplace.Shared.Enums;

namespace Task_Marketplace.Infrastructure.Specification.Specifications.Sort;

public class PriceSortStrategy : ISortStrategy
{
    public IQueryable<ProjectTask> Apply(
        IQueryable<ProjectTask> query,
        SortDirection direction)
    {
        return direction == SortDirection.Ascending
            ? query.OrderBy(task => task.Price)
            : query.OrderByDescending(task => task.Price);
    }
}
