using Blazor_Web_App.Modals;
using Blazor_Web_App.Resources;
using Blazor_Web_App.Services.Receivers.ProjectTasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Localization;
using Shared.Dtos.Requests;
using Shared.Dtos.Responses.ProjectTasks;
using Shared.Enums;
using System.Security.Claims;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Specification;
using Task_Marketplace.Shared.Enums;

namespace Blazor_Web_App.Components.Pages;

[Authorize]
public partial class Tasks : ComponentBase
{
    [Inject] public IProjectTaskService ProjectTaskService { get; set; } = null!;
    [Inject] public AuthenticationStateProvider AuthStateProvider { get; set; } = null!;
    [Inject] public NavigationManager Nav { get; set; } = null!;
    [Inject] public IStringLocalizer<SharedResources> Localizer { get; set; } = null!;

    private const int PageSize = 10;
    private const int FirstPage = 1;
    private const string LoginUri = "/login";

    private readonly ModalState _selectModal = new();
    private readonly ModalState _selectFormatModal = new();
    private readonly ModalState _selectTaskCreateModal = new();
    private readonly ModalState _responsesModal = new();
    private readonly ModalState _chatModal = new();
    private readonly ModalState _rateModal = new();
    private readonly ModalState _editModal = new();
    private readonly ModalState _attachmentsModal = new();

    private List<ProjectTaskDto>? ListTasks;
    private Guid CurrentUserId;
    private int CurrentPage = FirstPage;
    private int TotalPages = FirstPage;
    private bool IsLoading;
    private bool IsCustomer;
    private bool IsExecutor;
    private bool _initialized;
    private string ErrorMessage = string.Empty;
    private string PageTitleTextKey = ResourceKeys.MyTasks;
    private SearchTasksQuery? _searchTerm;
    private ProjectTaskDto? _editingTask;
    private ProjectTaskDto? _attachmentsModalTask;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender || _initialized)
        {
            return;
        }

        _initialized = true;

        var state = await AuthStateProvider.GetAuthenticationStateAsync();

        if (!state.User.Identity?.IsAuthenticated ?? true)
        {
            Nav.NavigateTo(LoginUri);
            return;
        }

        var idClaim = state.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(idClaim, out var userId))
        {
            Nav.NavigateTo(LoginUri);
            return;
        }

        IsCustomer = state.User.IsInRole(nameof(UserRole.Customer));
        IsExecutor = state.User.IsInRole(nameof(UserRole.Executor));
        PageTitleTextKey = IsCustomer ? ResourceKeys.MyTasks : ResourceKeys.AvailableTasks;
        CurrentUserId = userId;

        await LoadTasks();

        StateHasChanged();
    }

    private void OpenAttachmentsModal(Guid taskId)
    {
        _attachmentsModalTask = ListTasks?.FirstOrDefault(t => t.Id == taskId);
        _attachmentsModal.Open(taskId);
    }

    private bool ComputeCanUpload()
    {
        if (_attachmentsModalTask is null)
        {
            return false;
        }

        var isParticipant = _attachmentsModalTask.CustomerId == CurrentUserId
                            || _attachmentsModalTask.ExecutorId == CurrentUserId;

        var isOpen = _attachmentsModalTask.Status != ProjectTaskStatus.Done
                  && _attachmentsModalTask.Status != ProjectTaskStatus.Cancelled;

        return isParticipant && isOpen;
    }

    private async Task LoadTasks()
    {
        IsLoading = true;
        ErrorMessage = string.Empty;

        var searchQuery = (_searchTerm ?? new SearchTasksQuery(
            null,
            TaskField.Title,
            TaskField.StartsAt,
            SortDirection.Descending,
            null,
            null,
            null,
            null,
            null
        )) with
        {
            Page = new PageDto(CurrentPage, PageSize)
        };

        var result = await ProjectTaskService.SearchTasksAsync(searchQuery);

        if (result.IsSuccess && result.Value is not null)
        {
            ListTasks = result.Value.Collection.ToList();
            TotalPages = (int)Math.Ceiling(
                (double)result.Value.TotalCount / PageSize);

            if (TotalPages < FirstPage)
            {
                TotalPages = FirstPage;
            }
        }
        else
        {
            ErrorMessage = result.Message;
            ListTasks = new List<ProjectTaskDto>();
        }

        IsLoading = false;
    }

    private async Task HandleRespond(Guid taskId)
    {
        var result = await ProjectTaskService.RespondToTaskAsync(taskId);

        if (result.IsSuccess)
        {
            await LoadTasks();
        }
        else
        {
            ErrorMessage = result.Message;
        }
    }

    private async Task HandleTaskCreated()
    {
        CurrentPage = FirstPage;
        await LoadTasks();
    }

    private async Task HandleTaskDeleted(Guid taskId)
    {
        await LoadTasks();
    }

    private async Task HandleCancel(Guid taskId)
    {
        var result = await ProjectTaskService.CancelTaskAsync(taskId);

        if (result.IsSuccess)
        {
            await LoadTasks();
        }
        else
        {
            ErrorMessage = result.Message;
        }
    }

    private async Task HandleRated()
    {
        _rateModal.Close();
        await LoadTasks();
    }

    private async Task GoToPage(int page)
    {
        if (page < FirstPage || page > TotalPages)
        {
            return;
        }

        CurrentPage = page;

        await LoadTasks();
    }

    private void OpenEditModal(Guid taskId)
    {
        _editingTask = ListTasks?.FirstOrDefault(t => t.Id == taskId);

        if (_editingTask is null)
        {
            return;
        }

        _editModal.Open(taskId);
    }

    private async Task HandleTaskUpdated()
    {
        _editModal.Close();

        await LoadTasks();
    }

    private void OpenSelectDefaultModal(Guid taskId)
    {
        _selectModal.Close();

        _selectTaskCreateModal.Open(taskId);
    }

    private void OpenSelectFormatModal(Guid taskId)
    {
        _selectModal.Close();

        _selectFormatModal.Open(taskId);
    }

    private async Task HandleSearch(SearchTasksQuery query)
    {
        _searchTerm = query;
        CurrentPage = FirstPage;

        await LoadTasks();
    }
}