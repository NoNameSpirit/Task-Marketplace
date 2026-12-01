extern alias BlazorApp;

using FluentAssertions;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Commands;
using Xunit;
using ImportValidator = BlazorApp::Blazor_Web_App.Services.ImportStrategy.Validation.ImportValidator;
using JsonImportStrategy = BlazorApp::Blazor_Web_App.Services.ImportStrategy.Strategies.JsonImportStrategy;
using XmlImportStrategy = BlazorApp::Blazor_Web_App.Services.ImportStrategy.Strategies.XmlImportStrategy;

namespace Task_Marketplace.Tests.Task_Marketplace.Blazor_Web_App.ImportStrategy;

public class ImportTests
{
    private readonly JsonImportStrategy _jsonStrategy = new();
    private readonly XmlImportStrategy _xmlStrategy = new();
    private readonly ImportValidator _validator = new();

    [Fact]
    public void JsonParse_ValidJson_ReturnsTasks()
    {
        var json =
            """
            [
              {
                "title": "Task 1",
                "description": "Description 1",
                "price": 100,
                "startsAt": "2026-12-05T10:00:00+03:00",
                "endsAt": "2026-12-10T18:00:00+03:00"
              },
              {
                "title": "Task 2",
                "description": "Description 2",
                "price": 200,
                "startsAt": "2026-12-06T10:00:00+03:00",
                "endsAt": "2026-12-11T18:00:00+03:00"
              }
            ]
            """;

        var result = _jsonStrategy.Parse(json);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);
        result.Value![0].Title.Should().Be("Task 1");
        result.Value[1].Price.Should().Be(200);
    }

    [Fact]
    public void JsonParse_InvalidJson_ReturnsFailure()
    {
        var json = "{ invalid json }";

        var result = _jsonStrategy.Parse(json);

        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public void XmlParse_ValidXml_ReturnsTasks()
    {
        var xml =
            """
            <Tasks>
              <Task>
                <Title>Task 1</Title>
                <Description>Description 1</Description>
                <Price>100</Price>
                <StartsAt>2026-12-05T10:00:00+03:00</StartsAt>
                <EndsAt>2026-12-10T18:00:00+03:00</EndsAt>
              </Task>
              <Task>
                <Title>Task 2</Title>
                <Description>Description 2</Description>
                <Price>200</Price>
                <StartsAt>2026-12-06T10:00:00+03:00</StartsAt>
                <EndsAt>2026-12-11T18:00:00+03:00</EndsAt>
              </Task>
            </Tasks>
            """;

        var result = _xmlStrategy.Parse(xml);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);
        result.Value![0].Title.Should().Be("Task 1");
        result.Value[1].Price.Should().Be(200);
    }

    [Fact]
    public void XmlParse_InvalidXml_ReturnsFailure()
    {
        var xml = "<Tasks><Task></Tasks>";

        var result = _xmlStrategy.Parse(xml);

        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public void Validate_ValidTasks_ReturnsNoErrors()
    {
        var tasks = new List<CreateRequest>
        {
            new()
            {
                Title = "Task 1",
                Description = "Description",
                Price = 100,
                StartsAt = DateTimeOffset.UtcNow.AddDays(1),
                EndsAt = DateTimeOffset.UtcNow.AddDays(2)
            }
        };

        var result = _validator.Validate(tasks);

        result.HasErrors.Should().BeFalse();
    }

    [Fact]
    public void Validate_EmptyList_ReturnsError()
    {
        var result = _validator.Validate([]);

        result.HasErrors.Should().BeTrue();
        result.Errors.Should().Contain("No tasks found.");
    }

    [Fact]
    public void Validate_InvalidDateRange_ReturnsError()
    {
        var tasks = new List<CreateRequest>
        {
            new()
            {
                Title = "Task 1",
                Description = "Description",
                Price = 100,
                StartsAt = DateTimeOffset.UtcNow.AddDays(2),
                EndsAt = DateTimeOffset.UtcNow.AddDays(1)
            }
        };

        var result = _validator.Validate(tasks);

        result.HasErrors.Should().BeTrue();
        result.Errors.Should().Contain("Task 1: Start date must be earlier than end date.");
    }
}