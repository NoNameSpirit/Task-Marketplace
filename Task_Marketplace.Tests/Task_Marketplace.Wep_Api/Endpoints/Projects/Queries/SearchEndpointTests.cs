using FluentAssertions;
using Shared.Dtos.Requests;
using Shared.Enums;
using System.Net;
using System.Net.Http.Json;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Specification;
using Task_Marketplace.Shared.Enums;
using Task_Marketplace.Tests.Integration.Infrastructure;
using Xunit;

namespace Task_Marketplace.Tests.Integration.Endpoints.Projects.Queries;

[Collection("DBCollection")]
public class SearchEndpointTests(IntegrationTestFixture fixture)
{
    private static SearchTasksQuery CreateQuery()
    {
        return new SearchTasksQuery(
            SearchQuery: "Test",
            SearchBy: TaskField.Title,
            SortBy: TaskField.StartsAt,
            SortDirection: SortDirection.Descending,
            Status: null,
            Price: null,
            Date: null,
            Page: new PageDto(1, 10),
            ProjectRating: null
        );
    }

    [Fact]
    public async Task Search_WithoutAuthorization_ReturnsUnauthorized()
    {
        ProjectTestHelper.ClearAuthorization(fixture.Client);

        var response = await fixture.Client.PostAsJsonAsync(
            "/api/projecttask/search",
            CreateQuery());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Search_Customer_ReturnsOk()
    {
        var customer = await ProjectTestHelper.RegisterUserAsync(fixture.Client);
        ProjectTestHelper.Authorize(fixture.Client, customer.Token);

        var response = await fixture.Client.PostAsJsonAsync(
            "/api/projecttask/search",
            CreateQuery());

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Search_Executor_ReturnsOk()
    {
        var executor = await ProjectTestHelper.RegisterUserAsync(
            fixture.Client, UserRole.Executor);
        ProjectTestHelper.Authorize(fixture.Client, executor.Token);

        var response = await fixture.Client.PostAsJsonAsync(
            "/api/projecttask/search",
            CreateQuery());

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}