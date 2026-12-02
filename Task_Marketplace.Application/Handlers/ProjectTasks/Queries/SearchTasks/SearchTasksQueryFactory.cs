using Task_Marketplace.Application.Interfaces;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Specification;

namespace Task_Marketplace.Application.Handlers.ProjectTasks.Queries.SearchTasks;

public class SearchTasksQueryFactory
{
    public static ISearchTasksQuery Create(
        ICurrentUser currentUser,
        bool isCustomer,
        SearchTasksQuery query)
    {
        return isCustomer
            ? new SearchCustomerTasksQuery(currentUser.Id, query)
            : new SearchPublishedTasksQuery(query);
    }
}