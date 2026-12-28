using Blazor_Web_App.Constants;
using Blazor_Web_App.Services.ImportStrategy.Validation;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Commands;

namespace Blazor_Web_App.Services.ImportStrategy.Services;

public class ImportService(
    ImportStrategyFactory _factory,
    IValidator _validator) : IImportService
{
    public ImportResult Parse(
        string input,
        TaskImportFormat format)
    {
        var strategy = _factory.Create(format);

        var createRequestsResult = strategy.Parse(input);
        if (!createRequestsResult.IsSuccess)
        {
            return new ImportResult([createRequestsResult.Message], null);
        }
        var createRequests = createRequestsResult.Value!;

        var validatedRequests = _validator.Validate(createRequests);
        if (validatedRequests.HasErrors)
        {
            return new ImportResult(validatedRequests.Errors, null);
        }

        return new ImportResult(null, createRequests);
    }
}

public record ImportResult(
    List<string>? messages = null,
    List<CreateRequest>? createRequests = null)
{
    public List<string> Messages = messages ?? [];
    public List<CreateRequest> CreateRequests = createRequests ?? [];
    public bool IsSuccess => Messages.Count <= decimal.Zero;
};
