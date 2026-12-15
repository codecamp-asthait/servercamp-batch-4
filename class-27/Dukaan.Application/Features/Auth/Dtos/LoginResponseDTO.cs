namespace Dukaan.Application.Features.Auth.Dtos;

public record LoginResponseDTO(string Token, DateTime Expiration);