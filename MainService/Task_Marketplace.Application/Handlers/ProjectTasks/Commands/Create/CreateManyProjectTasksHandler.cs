using Domain.Configuration;
using Domain.Entities;
using MediatR;
using Shared.Dtos.Responses;
using Shared.Dtos.Responses.ProjectTasks;
using Shared.Enums;
using Task_Marketplace.Application.Interfaces;
using Task_Marketplace.Application.Interfaces.Repositories.ProjectTasks;
using Task_Marketplace.Application.Mappers;

namespace Task_Marketplace.Application.Handlers.ProjectTasks.Commands.Create;

public class CreateManyProjectTasksHandler
    : IRequestHandler<CreateManyProjectTasksCommand, Result<List<ProjectTaskDto>>>
{
    private readonly IProjectTaskCommandRepository _commandRepository;
    private readonly ICurrentUser _currentUser;
    private readonly string _currency;

    public CreateManyProjectTasksHandler(
        IProjectTaskCommandRepository commandRepository,
        AppConfiguration appConfig,
        ICurrentUser currentUser)
    {
        _commandRepository = commandRepository;
        _currency = appConfig.Currency;
        _currentUser = currentUser;
    }

    public async Task<Result<List<ProjectTaskDto>>> Handle(
        CreateManyProjectTasksCommand request,
        CancellationToken cancellationToken)
    {
        var projectTasks = new List<ProjectTask>();

        foreach (var task in request.Tasks)
        {
            var result = ProjectTask.Create(
                task.Title,
                task.Description,
                task.Price,
                task.StartsAt,
                task.EndsAt,
                _currentUser.Id);

            if (!result.IsSuccess)
            {
                return Result<List<ProjectTaskDto>>.Failure(
                    result.Message,
                    ErrorType.Validation);
            }

            projectTasks.Add(result.Value!);
        }

        await _commandRepository.AddRangeAsync(
            projectTasks,
            cancellationToken);

        var dtos = projectTasks
            .Select(task => ProjectTaskMapper.ToDto(task, _currency))
            .ToList();

        return Result<List<ProjectTaskDto>>.Success(dtos);
    }
}