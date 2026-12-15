namespace Dukaan.Application.Features.Tenants.Dtos;

public record RegisterDto(
    string Email,
    string PhoneNumber,
    string Password,
    string StoreName,
    string Slug,
    string Category,
    string Country);

public record RegisterResponseDto(
    string tenantId,
    string StoreName);