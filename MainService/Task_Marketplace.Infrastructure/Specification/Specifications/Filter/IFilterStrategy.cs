using Domain.Entities;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Specification;

namespace Task_Marketplace.Infrastructure.Specification.Specifications.Filter;

public interface IFilterStrategy
{
    IQueryable<ProjectTask> Apply(IQueryable<ProjectTask> query, SearchTasksQuery searchTerm);
}
