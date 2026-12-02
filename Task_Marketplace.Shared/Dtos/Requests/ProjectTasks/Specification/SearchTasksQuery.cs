using Shared.Dtos.Requests;
using Shared.Enums;
using Task_Marketplace.Shared.Enums;

namespace Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Specification;

public record SearchTasksQuery(
    string? SearchQuery,
    TaskField SearchBy,
    TaskField? SortBy,
    SortDirection? SortDirection,
    ProjectTaskStatus? Status,
    PriceDto? Price,
    DateDto? Date,
    PageDto? Page,
    decimal? ProjectRating
);
