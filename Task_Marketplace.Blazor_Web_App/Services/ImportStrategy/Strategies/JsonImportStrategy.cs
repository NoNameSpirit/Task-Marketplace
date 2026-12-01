using Blazor_Web_App.Constants;
using Shared.Dtos.Responses;
using System.Text.Json;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Commands;

namespace Blazor_Web_App.Services.ImportStrategy.Strategies;

public class JsonImportStrategy : IImportStrategy
{
    private JsonSerializerOptions _options = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true,
        AllowTrailingCommas = true
    };

    public TaskImportFormat Format => TaskImportFormat.Json;

    public Result<List<CreateRequest>> Parse(string input)
    {
        List<CreateRequest> createRequests = [];
        try
        {
            createRequests = JsonSerializer.Deserialize<List<CreateRequest>>(input, _options) ?? [];
        }
        catch (JsonException exception)
        {
            return Result<List<CreateRequest>>.Failure(exception.Message);
        }

        return Result<List<CreateRequest>>.Success(createRequests);
    }
}
