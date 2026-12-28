using MediatR;
using Shared.Dtos.Responses;
using Shared.Dtos.Responses.ProjectTasks;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Commands;

namespace Task_Marketplace.Application.Handlers.ProjectTasks.Commands.Create;

public record CreateManyProjectTasksCommand(
    List<CreateRequest> Tasks) : IRequest<Result<List<ProjectTaskDto>>>;