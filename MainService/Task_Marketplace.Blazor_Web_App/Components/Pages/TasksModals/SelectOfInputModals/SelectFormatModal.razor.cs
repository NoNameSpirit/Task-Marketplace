using Blazor_Web_App.Constants;
using Blazor_Web_App.Resources;
using Blazor_Web_App.Services.ImportStrategy.Services;
using Blazor_Web_App.Services.Receivers.ProjectTasks;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace Blazor_Web_App.Components.Pages.TasksModals.SelectOfInputModals;

partial class SelectFormatModal : ComponentBase
{
    [Inject] public IProjectTaskService ProjectTaskService { get; set; } = null!;
    [Inject] public IStringLocalizer<SharedResources> Localizer { get; set; } = null!;
    [Inject] public IImportService ImportService { get; set; } = null!;

    private Dictionary<TaskImportFormat, string> _formatPlaceHolders = new()
    {
        [TaskImportFormat.Json] =
        """
        [
          {
            "title": "Task 1",
            "description": "Task description",
            "price": 100,
            "startsAt": "2026-12-05T10:00:00+03:00",
            "endsAt": "2026-12-10T18:00:00+03:00"
          }
        ]
        """,

        [TaskImportFormat.Xml] =
        """
        <Tasks>
          <Task>
            <Title>Task 1</Title>
            <Description>Task description</Description>
            <Price>100</Price>
            <StartsAt>2026-12-05T10:00:00+03:00</StartsAt>
            <EndsAt>2026-12-10T18:00:00+03:00</EndsAt>
          </Task>
        </Tasks>
        """
    };

    [Parameter] public bool IsVisible { get; set; }

    [Parameter] public EventCallback OnCreated { get; set; }

    [Parameter] public EventCallback OnClose { get; set; }

    public TaskImportFormat Format = TaskImportFormat.Json;
    public string InputText = string.Empty;

    private bool IsSubmitting;
    private List<string> ErrorMessages = [];

    protected override void OnInitialized()
    {
        InputText = _formatPlaceHolders[Format];
    }

    private async Task SubmitTask()
    {
        IsSubmitting = true;
        ErrorMessages = [];

        try
        {
            var importResult = ImportService.Parse(InputText, Format);
            if (!importResult.IsSuccess)
            {
                ErrorMessages = importResult.Messages;
                return;
            }

            var result = await ProjectTaskService.CreateTasksAsync(importResult.CreateRequests);
            if (!result.IsSuccess)
            {
                ErrorMessages = [result.Message];
                return;
            }

            await OnCreated.InvokeAsync();
            await OnClose.InvokeAsync();
        }
        finally
        {
            IsSubmitting = false;
        }
    }

    public void OnFormatChanged(TaskImportFormat format)
    {
        Format = format;
        InputText = _formatPlaceHolders[Format];
    }
}
