using NXAI.Customer.Application.Contracts.Dtos;
using NXAI.Customer.Application.Contracts.Interfaces;
using NXAI.Customer.Domain.Repositories;
using NXAI.Customer.Domain.Rules;
using NXAI.Devices.Application.Contracts.Interfaces;

namespace NXAI.Customer.Application.Services;

public sealed class RegulationResolveService(
    IRegulationStrategyRepository strategyRepo,
    IRegulationStrategyBundleService bundleService,
    IDeviceRegulationContextReader deviceContextReader) : AbstractAppService, IRegulationResolveService
{
    /// <inheritdoc />
    public async Task<RegulationResolvedDto?> ResolveByDeviceIdAsync(
        long deviceId,
        CancellationToken cancellationToken = default)
    {
        var context = await deviceContextReader.GetAsync(deviceId, cancellationToken);
        if (context is null)
        {
            return null;
        }

        return await ResolveInternalAsync(
            context.CustomerId,
            context.DeviceModelMaterialId,
            deviceId,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<RegulationResolvedDto?> ResolveByLegacyCustomerIdAsync(
        long legacyCustomerId,
        long? deviceModelMaterialId = null,
        CancellationToken cancellationToken = default)
    {
        if (legacyCustomerId <= 0)
        {
            return null;
        }

        return await ResolveInternalAsync(legacyCustomerId, deviceModelMaterialId, null, cancellationToken);
    }

    private async Task<RegulationResolvedDto?> ResolveInternalAsync(
        long? legacyCustomerId,
        long? deviceModelMaterialId,
        long? deviceId,
        CancellationToken cancellationToken)
    {
        Domain.Aggregates.RegulationStrategy? strategy = null;
        var source = RegulationResolveSource.Global;

        if (legacyCustomerId is > 0)
        {
            strategy = await strategyRepo.ResolveActiveCustomerStrategyAsync(
                legacyCustomerId.Value,
                deviceModelMaterialId,
                cancellationToken);
            if (strategy is not null)
            {
                source = RegulationResolveSource.Customer;
            }
        }

        if (strategy is null)
        {
            strategy = await strategyRepo.ResolveGlobalStrategyAsync(deviceModelMaterialId, cancellationToken);
            source = RegulationResolveSource.Global;
        }

        if (strategy is null)
        {
            return null;
        }

        var bundle = await bundleService.GetBundleAsync(strategy.Id, cancellationToken);
        if (bundle is null)
        {
            return null;
        }

        return new RegulationResolvedDto
        {
            Source = strategy.ScopeType == RegulationTemplateScopeTypes.Customer
                ? RegulationResolveSource.Customer
                : source,
            DeviceId = deviceId,
            LegacyCustomerId = legacyCustomerId,
            DeviceModelMaterialId = deviceModelMaterialId,
            Strategy = bundle.Strategy,
            Rules = bundle.Rules,
        };
    }
}
