using Blazor_Web_App.Constants;
using Shared.Dtos.Responses;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Commands;

namespace Blazor_Web_App.Services.ImportStrategy.Strategies;

public interface IImportStrategy
{
    TaskImportFormat Format { get; }

    Result<List<CreateRequest>> Parse(string input);
}
