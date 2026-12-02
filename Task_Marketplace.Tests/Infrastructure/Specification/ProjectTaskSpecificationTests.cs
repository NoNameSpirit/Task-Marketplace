using Domain.Entities;
using FluentAssertions;
using Shared.Enums;
using Task_Marketplace.Infrastructure.Specification.Specifications;
using Task_Marketplace.Infrastructure.Specification.Specifications.Filter;
using Task_Marketplace.Infrastructure.Specification.Specifications.Search;
using Task_Marketplace.Infrastructure.Specification.Specifications.Sort;
using Task_Marketplace.Shared.Dtos.Requests;
using Task_Marketplace.Shared.Dtos.Requests.ProjectTasks.Specification;
using Task_Marketplace.Shared.Enums;
using Xunit;

namespace Task_Marketplace.Tests.Infrastructure.Specification;

public class ProjectTaskSpecificationTests
{
    private static readonly DateTimeOffset BaseDate =
        DateTimeOffset.UtcNow.AddDays(10);

    private static ProjectTask CreateTask(
        string title,
        string description,
        decimal price,
        int startDays,
        int endDays)
    {
        return ProjectTask.Create(
            title,
            description,
            price,
            BaseDate.AddDays(startDays),
            BaseDate.AddDays(endDays),
            Guid.NewGuid()
        ).Value!;
    }

    private static ProjectTaskSpecification CreateSpecification()
    {
        var searchApplier = new SearchStrategyApplier(
        [
            new TitleSearchStrategy(),
            new DescriptionSearchStrategy()
        ]);

        var filterApplier = new FilterStrategyApplier(
        [
            new PriceFilterStrategy(),
            new StatusFilterStrategy(),
            new DateFilterStrategy(),
            new RatingFilterStrategy()
        ]);

        var sortApplier = new SortStrategyApplier(
        [
            new PriceSortStrategy(),
            new StartsAtSortStrategy(),
            new EndsAtSortStrategy()
        ]);

        return new ProjectTaskSpecification(
            searchApplier,
            filterApplier,
            sortApplier);
    }

    [Fact]
    public void Apply_SearchAndFilters_ReturnsMatchingTasksSortedByPrice()
    {
        var matchingTask1 = CreateTask("Website design", "Landing page", 100, 3, 5);
        var matchingTask2 = CreateTask("Website development", "Web application", 80, 4, 6);
        var wrongTitle = CreateTask("Mobile application", "Website", 70, 3, 5);
        var wrongPrice = CreateTask("Website testing", "Testing", 300, 3, 5);
        var wrongDate = CreateTask("Website outside period", "Testing", 90, 12, 14);
        var wrongStatus = CreateTask("Website cancelled", "Testing", 90, 3, 5);

        wrongStatus.Cancel(wrongStatus.CustomerId);

        var tasks = new[]
        {
            matchingTask1,
            matchingTask2,
            wrongTitle,
            wrongPrice,
            wrongDate,
            wrongStatus
        };

        var searchQuery = new SearchTasksQuery(
            SearchQuery: "Website",
            SearchBy: TaskField.Title,
            SortBy: TaskField.Price,
            SortDirection: SortDirection.Ascending,
            Status: ProjectTaskStatus.Published,
            Price: new PriceDto(50, 200),
            Date: new DateDto(
                BaseDate.AddDays(2),
                BaseDate.AddDays(8)),
            Page: null,
            ProjectRating: null
        );

        var specification = CreateSpecification();

        var result = specification
            .Apply(tasks.AsQueryable(), searchQuery)
            .ToList();

        result.Should().Equal(matchingTask2, matchingTask1);
    }

    [Fact]
    public void Apply_WithoutSearchFiltersAndSorting_ReturnsAllTasks()
    {
        var tasks = new[]
        {
            CreateTask("First task", "Description one", 100, 3, 5),
            CreateTask("Second task", "Description two", 200, 4, 6)
        };

        var searchQuery = new SearchTasksQuery(
            SearchQuery: null,
            SearchBy: TaskField.Title,
            SortBy: null,
            SortDirection: null,
            Status: null,
            Price: null,
            Date: null,
            Page: null,
            ProjectRating: null
        );

        var specification = CreateSpecification();

        var result = specification
            .Apply(tasks.AsQueryable(), searchQuery)
            .ToList();

        result.Should().HaveCount(2);
    }
}