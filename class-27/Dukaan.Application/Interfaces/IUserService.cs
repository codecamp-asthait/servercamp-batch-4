using Dukaan.Application.Dtos;
using Dukaan.Application.Features.Auth.Dtos;

namespace Dukaan.Application.Interfaces;

public interface IUserService
{
    Task<bool> CreateMerchantAsync(MerchantDto merchant, string password);
    Task<LoginResponseDTO> LoginMerchantAsync(LoginRequestDTO request);
}