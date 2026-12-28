using Blazor_Web_App.Constants;
using Shared.Dtos.Responses;
using System.Xml;
using System.Xml.Linq;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Commands;

namespace Blazor_Web_App.Services.ImportStrategy.Strategies;

public class XmlImportStrategy : IImportStrategy
{
    public TaskImportFormat Format => TaskImportFormat.Xml;

    public Result<List<CreateRequest>> Parse(string input)
    {
        List<CreateRequest> createRequests = [];
        try
        {
            var document = XDocument.Parse(input);

            createRequests = document.Root!.Elements("Task")
                .Select(x => new CreateRequest
                {
                    Title = (string?)x.Element("Title") ?? string.Empty,
                    Description = (string?)x.Element("Description") ?? string.Empty,
                    Price = (decimal?)x.Element("Price") ?? decimal.Zero,
                    StartsAt = (DateTimeOffset?)x.Element("StartsAt") ?? default,
                    EndsAt = (DateTimeOffset?)x.Element("EndsAt") ?? default
                })
                .ToList();
        }
        catch (Exception exception)
            when (exception is XmlException || exception is FormatException)
        {
            return Result<List<CreateRequest>>.Failure(exception.Message);
        }

        return Result<List<CreateRequest>>.Success(createRequests);
    }
}
