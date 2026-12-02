namespace Task_Marketplace.Shared.Dtos.Requests;

public record class DateDto(
    DateTimeOffset? From,
    DateTimeOffset? To);
