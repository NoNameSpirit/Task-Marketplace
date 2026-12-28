using Domain.Entities;
using Task_Marketplace.Shared.Enums;

namespace Task_Marketplace.Infrastructure.Specification.Specifications.Sort;

public interface ISortStrategy
{
    IQueryable<ProjectTask> Apply(
        IQueryable<ProjectTask> query,
        SortDirection direction);
}
