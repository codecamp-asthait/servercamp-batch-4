
using Dukaan.Domain.Tenants;
using Dukaan.Application.Dtos;
using Dukaan.Application.Interfaces;
using Dukaan.Application.Features.Tenants.Dtos;

namespace Dukaan.Application.Features.Tenants.Services;

public class TenantService(
    IRepository<Tenant> tenantRepository,
    IUserService userService) : ITenantService
{
    public async Task<RegisterResponseDto> RegisterMerchantAsync(RegisterDto registerDto)
    {
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            StoreName = registerDto.StoreName,
            Slug = registerDto.Slug,
            Category = registerDto.Category,
            Country = registerDto.Country
        };

        await tenantRepository.AddAsync(tenant);
        await tenantRepository.SaveChangesAsync();

        var merchant = new MerchantDto(
            registerDto.Email,
            registerDto.PhoneNumber,
            registerDto.StoreName,
            registerDto.Slug,
            registerDto.Category,
            registerDto.Country,
            tenant.Id
        );

        var result = await userService.CreateMerchantAsync(merchant, registerDto.Password);

        if (!result)
        {
            throw new InvalidOperationException("Failed to create merchant.");
        }

        return new RegisterResponseDto(
            tenantId: tenant.Id.ToString(),
            StoreName: tenant.StoreName
        );
    }
}