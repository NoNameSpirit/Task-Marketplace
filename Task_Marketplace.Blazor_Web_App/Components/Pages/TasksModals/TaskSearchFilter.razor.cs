using Microsoft.AspNetCore.Components;
using Shared.Enums;
using Task_Marketplace.Shared.Dtos.Requests;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Specification;
using Task_Marketplace.Shared.Enums;

namespace Blazor_Web_App.Components.Pages.TasksModals;

public partial class TaskSearchFilter : ComponentBase
{
    [Parameter]
    public EventCallback<SearchTasksQuery> OnSearch { get; set; }

    private string _searchQuery = string.Empty;
    private TaskField _searchBy = TaskField.Title;
    private decimal? _minPrice;
    private decimal? _maxPrice;
    private ProjectTaskStatus? _status;
    private DateTime? _dateFrom;
    private DateTime? _dateTo;
    private decimal? _projectRating;

    private TaskField? _sortBy = TaskField.StartsAt;
    private SortDirection? _sortDirection = SortDirection.Descending;

    private async Task ApplySearch()
    {
        var price = _minPrice.HasValue || _maxPrice.HasValue
            ? new PriceDto(_minPrice, _maxPrice) : null;

        DateDto? date;
        if (_dateFrom.HasValue || _dateTo.HasValue)
        {
            date = new DateDto(
                _dateFrom.HasValue ? new DateTimeOffset(DateTime.SpecifyKind(_dateFrom.Value, DateTimeKind.Utc)) : null,
                _dateTo.HasValue ? new DateTimeOffset(DateTime.SpecifyKind(_dateTo.Value.AddDays(1).AddTicks(-1), DateTimeKind.Utc)) : null);
        }
        else
        {
            date = null;
        }

        var query = new SearchTasksQuery(
            SearchQuery: string.IsNullOrWhiteSpace(_searchQuery) ? null : _searchQuery,
            SearchBy: _searchBy,
            SortBy: _sortBy,
            SortDirection: _sortDirection,
            Status: _status,
            Price: price,
            Date: date,
            Page: null,
            ProjectRating: _projectRating
        );

        await OnSearch.InvokeAsync(query);
    }

    private async Task ClearSearch()
    {
        _searchQuery = string.Empty;
        _searchBy = TaskField.Title;
        _minPrice = null;
        _maxPrice = null;
        _status = null;
        _dateFrom = null;
        _dateTo = null;
        _projectRating = null;
        _sortBy = TaskField.StartsAt;
        _sortDirection = SortDirection.Descending;

        await ApplySearch();
    }
}