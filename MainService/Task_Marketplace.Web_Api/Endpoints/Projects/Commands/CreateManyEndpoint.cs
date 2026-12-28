using MediatR;
using Shared.Dtos.Responses.ProjectTasks;
using Shared.Enums;
using System.Security.Claims;
using Task_Marketplace.Application.Handlers.ProjectTasks.Commands.Create;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Commands;

namespace Web_Api.Controllers.Projects;

public class CreateManyEndpoint(IMediator _mediatr)
    : BaseEndpoint<List<CreateRequest>, List<ProjectTaskDto>>
{
    public override void Configure()
    {
        Post("import");
        Group<ProjectTaskGroup>();
        Claims(ClaimTypes.NameIdentifier);
        Roles(nameof(UserRole.Customer));
    }

    public override async Task HandleAsync(
        List<CreateRequest> requests,
        CancellationToken cancellationToken = default)
    {
        var command = new CreateManyProjectTasksCommand(requests);

        var result = await _mediatr.Send(command, cancellationToken);

        if (await SendIfFailureAsync(result, cancellationToken))
        {
            return;
        }

        await Send.OkAsync(result.Value!, cancellationToken);
    }
}