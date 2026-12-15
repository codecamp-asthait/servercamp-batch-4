using Dukaan.Application.Dtos;

namespace Dukaan.Application.Interfaces;

public interface IUserService
{
    Task<bool> CreateMerchantAsync(MerchantDto merchant, string password);
}