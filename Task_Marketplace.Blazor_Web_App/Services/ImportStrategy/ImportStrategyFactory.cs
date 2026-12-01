using Blazor_Web_App.Constants;
using Blazor_Web_App.Services.ImportStrategy.Strategies;

namespace Blazor_Web_App.Services.ImportStrategy;

public class ImportStrategyFactory(IEnumerable<IImportStrategy> _strategies)
{
    public IImportStrategy Create(TaskImportFormat format)
    {
        return _strategies.FirstOrDefault(x => x.Format == format)
            ?? _strategies.First(x => x.Format == TaskImportFormat.Json);
    }
}
