namespace Task_Marketplace.Shared.Dtos.Requests;

public record class PriceDto(
    decimal? Min,
    decimal? Max);
