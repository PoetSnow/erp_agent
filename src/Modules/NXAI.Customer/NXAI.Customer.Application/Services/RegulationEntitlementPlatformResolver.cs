using NXAI.Customer.Application.Contracts.Enums;
using NXAI.Customer.Domain.Aggregates;

namespace NXAI.Customer.Application.Services;

internal static class RegulationEntitlementPlatformConstants
{
    public const long ConfigRowId = 1;
}

public sealed class RegulationEntitlementPlatformResolver(
    IEfBasicRepository<RegulationEntitlementPlatformConfig> configRepo,
    IEfBasicRepository<RegulationEntitlementSku> skuRepo)
{
    public async Task<RegulationEntitlementPlatformConfig> GetOrCreateConfigAsync()
    {
        var row = await configRepo.GetAsync(RegulationEntitlementPlatformConstants.ConfigRowId);
        if (row is not null)
        {
            return row;
        }

        row = new RegulationEntitlementPlatformConfig
        {
            Id = RegulationEntitlementPlatformConstants.ConfigRowId,
        };
        await configRepo.InsertAsync(row);
        return row;
    }

    public Task SaveConfigAsync(RegulationEntitlementPlatformConfig config) =>
        configRepo.UpdateAsync(config);

    public async Task<RegulationEntitlementSku?> ResolveDefaultSkuAsync()
    {
        var config = await configRepo.GetAsync(RegulationEntitlementPlatformConstants.ConfigRowId);
        if (config?.DefaultSkuId is not > 0)
        {
            return null;
        }

        var sku = await skuRepo.GetAsync(config.DefaultSkuId.Value);
        if (sku is null || sku.IsDeleted || !sku.Status
            || sku.SkuScope != (int)RegulationEntitlementSkuScope.Platform)
        {
            return null;
        }

        return sku;
    }

    public async Task<RegulationEntitlementPlatformConfigDto> BuildConfigDtoAsync()
    {
        var config = await configRepo.GetAsync(RegulationEntitlementPlatformConstants.ConfigRowId);
        var sku = await ResolveDefaultSkuAsync();
        if (sku is null)
        {
            return new RegulationEntitlementPlatformConfigDto
            {
                DefaultSkuId = config?.DefaultSkuId,
            };
        }

        return new RegulationEntitlementPlatformConfigDto
        {
            DefaultSkuId = sku.Id,
            DefaultSkuName = sku.Name,
            EntitlementSpec = RegulationJsonSerializer.DeserializeEntitlementSpec(sku.EntitlementSpecJson),
        };
    }
}
