using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Commands;

namespace Blazor_Web_App.Services.ImportStrategy.Validation;

public interface IValidator
{
    ValidationResult Validate(List<CreateRequest> tasks);
}
