using Domain.Configuration;
using Domain.Entities;
using FluentAssertions;
using NSubstitute;
using Shared.Dtos.Requests;
using Shared.Dtos.Responses;
using Task_Marketplace.Application.Handlers.ProjectTasks.Queries.SearchTasks;
using Task_Marketplace.Application.Interfaces.Repositories.ProjectTasks;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Specification;
using Task_Marketplace.Shared.Enums;
using Xunit;

namespace Task_Marketplace.Tests.Application.ProjectTasks.Queries.SearchTasks;

public class SearchCustomerTasksHandlerTests
{
    private readonly IProjectTaskQueryRepository _queryRepository = Substitute.For<IProjectTaskQueryRepository>();
    private readonly SearchCustomerTasksHandler _handler;

    private const string _currency = "$";
    private const string _searchQuery = "test";
    private readonly Guid _customerId = Guid.NewGuid();

    public SearchCustomerTasksHandlerTests()
    {
        var appConfig = new AppConfiguration { Currency = _currency };
        _handler = new SearchCustomerTasksHandler(_queryRepository, appConfig);
    }

    [Fact]
    public async Task Handle_CorrectData_ReturnSuccess()
    {
        var searchTasksQuery = new SearchTasksQuery(
            _searchQuery,
            TaskField.Title,
            TaskField.StartsAt,
            SortDirection.Descending,
            null,
            null,
            null,
            new PageDto(1, 10),
            null);

        var query = new SearchCustomerTasksQuery(_customerId, searchTasksQuery);
        var pagedResult = PagedResult<ProjectTask>.Empty(1, 10);

        _queryRepository
            .SearchByCustomerIdAsync(
                _customerId,
                Arg.Any<SearchTasksQuery>(),
                Arg.Any<CancellationToken>())
            .Returns(pagedResult);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
    }
}