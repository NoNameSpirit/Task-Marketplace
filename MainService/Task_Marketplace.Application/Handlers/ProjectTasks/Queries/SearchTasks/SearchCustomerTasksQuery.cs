using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Specification;

namespace Task_Marketplace.Application.Handlers.ProjectTasks.Queries.SearchTasks;

public record SearchCustomerTasksQuery(
    Guid CustomerId,
    SearchTasksQuery Query) : ISearchTasksQuery;