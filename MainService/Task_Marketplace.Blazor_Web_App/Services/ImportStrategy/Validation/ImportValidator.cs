using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Commands;

namespace Blazor_Web_App.Services.ImportStrategy.Validation;

public class ImportValidator : IValidator
{
    private const string NoTasksFound = "No tasks found.";
    private const string TitleRequired = "Task {0}: Title is required.";
    private const string DatesRequired = "Task {0}: Start and end dates are required.";
    private const string InvalidDateRange = "Task {0}: Start date must be earlier than end date.";

    public ValidationResult Validate(List<CreateRequest> tasks)
    {
        var errors = new List<string>();

        if (tasks.Count == decimal.Zero)
        {
            errors.Add(NoTasksFound);
        }

        for (int i = 0, offset = 1; i < tasks.Count; i++)
        {
            var task = tasks[i];
            var taskNumber = i + offset;

            if (string.IsNullOrWhiteSpace(task.Title))
            {
                errors.Add(string.Format(TitleRequired, taskNumber));
            }

            if (task.StartsAt == default || task.EndsAt == default)
            {
                errors.Add(string.Format(DatesRequired, taskNumber));
            }
            else if (task.StartsAt >= task.EndsAt)
            {
                errors.Add(string.Format(InvalidDateRange, taskNumber));
            }
        }

        return new ValidationResult(errors);
    }
}

public record ValidationResult(List<string> errors)
{
    public List<string> Errors = errors ?? [];
    public bool HasErrors => Errors.Any();
}