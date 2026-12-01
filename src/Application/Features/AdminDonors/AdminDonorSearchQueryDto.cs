namespace Application.Features.AdminDonors;

public record AdminDonorSearchQueryDto(
    string? Query,
    string? BloodType,
    string? Status,
    string? City,
    int PageNumber,
    int PageSize
);
