using Blazor_Web_App.Constants;

namespace Blazor_Web_App.Services.ImportStrategy.Services;

public interface IImportService
{
    ImportResult Parse(string input, TaskImportFormat format);
}
