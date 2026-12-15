using dukaan.service.Dtos;
using dukaan.service.Entities;
using dukaan.service.Repositories;
using Microsoft.AspNetCore.Identity;

namespace dukaan.service.Services;

public class TenantService(
    IRepository<Tenant> tenantRepository,
    UserManager<Merchant> userManager) : ITenantService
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

        var merchant = new Merchant
        {
            UserName = registerDto.Email,
            Email = registerDto.Email,
            PhoneNumber = registerDto.PhoneNumber,
            TenantId = tenant.Id
        };

        var result = await userManager.CreateAsync(merchant, registerDto.Password);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException("Failed to create merchant.");
        }

        return new RegisterResponseDto(
            tenantId: tenant.Id.ToString(),
            StoreName: tenant.StoreName
        );
    }
}