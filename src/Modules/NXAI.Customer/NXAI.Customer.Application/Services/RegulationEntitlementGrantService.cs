using NXAI.Customer.Domain.Queries;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Application.Services;

public sealed class RegulationEntitlementGrantService(
    IRegulationEntitlementGrantRepository grantRepo,
    IRegulationEntitlementGrantQuery grantQuery,
    IEfBasicRepository<CustomerProfile> customerRepo,
    IEfBasicRepository<RegulationEntitlementSku> skuRepo,
    IEfBasicRepository<RegulationEntitlementOrder> orderRepo,
    RegulationEntitlementPlatformResolver platformResolver) : AbstractAppService, IRegulationEntitlementGrantService
{
    public async Task<ServiceResult> RevokeAsync(long id, RegulationEntitlementGrantRevokeDto input)
    {
        input.TrimStringFields();
        var entity = await grantRepo.GetForWriteAsync(id);
        if (entity is null)
        {
            return Problem(HttpStatusCode.NotFound, "Grant does not exist");
        }

        if (entity.Status != (int)RegulationEntitlementGrantStatus.Active)
        {
            return Problem(HttpStatusCode.BadRequest, "Only active grants can be revoked");
        }

        entity.Status = (int)RegulationEntitlementGrantStatus.Revoked;
        if (!string.IsNullOrWhiteSpace(input.Remark))
        {
            entity.Remark = input.Remark;
        }

        await grantRepo.UpdateAsync(entity);
        return ServiceResult();
    }

    public async Task<PageModelDto<RegulationEntitlementGrantDto>> GetPagedAsync(RegulationEntitlementGrantSearchDto input)
    {
        var result = await grantQuery.SearchAsync(new RegulationEntitlementGrantSearchCriteria
        {
            CustomerId = input.CustomerId,
            Status = input.Status.HasValue ? (int)input.Status.Value : null,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<RegulationEntitlementGrantDto>(input);
        }

        var customerIds = result.Items.Select(x => x.CustomerId).Distinct().ToList();
        var skuIds = result.Items.Select(x => x.SkuId).Distinct().ToList();
        var orderIds = result.Items.Where(x => x.OrderId.HasValue).Select(x => x.OrderId!.Value).Distinct().ToList();

        var customers = await customerRepo.Where(x => customerIds.Contains(x.Id)).ToListAsync();
        var skus = await skuRepo.Where(x => skuIds.Contains(x.Id)).ToListAsync();
        var orders = orderIds.Count > 0
            ? await orderRepo.Where(x => orderIds.Contains(x.Id)).ToListAsync()
            : [];

        var customerMap = customers.ToDictionary(x => x.Id, x => x.Name);
        var skuMap = skus.ToDictionary(x => x.Id, x => x.Name);
        var orderMap = orders.ToDictionary(x => x.Id, x => x.OrderNo);

        var dtos = result.Items.Select(g => new RegulationEntitlementGrantDto
        {
            Id = g.Id,
            CustomerId = g.CustomerId,
            CustomerName = customerMap.GetValueOrDefault(g.CustomerId),
            SkuId = g.SkuId,
            SkuName = skuMap.GetValueOrDefault(g.SkuId),
            OrderId = g.OrderId,
            OrderNo = g.OrderId.HasValue ? orderMap.GetValueOrDefault(g.OrderId.Value) : null,
            EntitlementSpec = RegulationJsonSerializer.DeserializeEntitlementSpec(g.SpecJson),
            EffectiveFrom = g.EffectiveFrom,
            ExpireAt = g.ExpireAt,
            Status = (RegulationEntitlementGrantStatus)g.Status,
            Source = (RegulationEntitlementOrderSource)g.Source,
            Remark = g.Remark,
            CreateTime = g.CreateTime,
        }).ToList();

        return new PageModelDto<RegulationEntitlementGrantDto>(input, dtos, result.Total);
    }

    public async Task<RegulationEntitlementEffectiveDto> GetEffectiveForCustomerAsync(long customerId)
    {
        var activeGrants = await grantRepo.ListActiveByCustomerAsync(customerId);
        var specs = activeGrants.Select(x => RegulationJsonSerializer.DeserializeEntitlementSpec(x.SpecJson)).ToList();
        var merged = RegulationEntitlementSpecHelper.Merge(specs);

        var customer = await customerRepo.GetAsync(customerId);
        var skuIds = activeGrants.Select(x => x.SkuId).Distinct().ToList();
        var skus = skuIds.Count > 0
            ? await skuRepo.Where(x => skuIds.Contains(x.Id)).ToListAsync()
            : [];
        var skuMap = skus.ToDictionary(x => x.Id, x => x.Name);
        var orderIds = activeGrants.Where(x => x.OrderId.HasValue).Select(x => x.OrderId!.Value).Distinct().ToList();
        var orders = orderIds.Count > 0
            ? await orderRepo.Where(x => orderIds.Contains(x.Id)).ToListAsync()
            : [];
        var orderMap = orders.ToDictionary(x => x.Id, x => x.OrderNo);

        return new RegulationEntitlementEffectiveDto
        {
            CustomerId = customerId,
            HasPaidEntitlement = activeGrants.Count > 0,
            Scope = "customer",
            EntitlementSpec = merged,
            LatestExpireAt = activeGrants.Where(x => x.ExpireAt.HasValue).Select(x => x.ExpireAt).Max(),
            ActiveGrants = activeGrants.Select(g => new RegulationEntitlementGrantDto
            {
                Id = g.Id,
                CustomerId = g.CustomerId,
                CustomerName = customer?.Name,
                SkuId = g.SkuId,
                SkuName = skuMap.GetValueOrDefault(g.SkuId),
                OrderId = g.OrderId,
                OrderNo = g.OrderId.HasValue ? orderMap.GetValueOrDefault(g.OrderId.Value) : null,
                EntitlementSpec = RegulationJsonSerializer.DeserializeEntitlementSpec(g.SpecJson),
                EffectiveFrom = g.EffectiveFrom,
                ExpireAt = g.ExpireAt,
                Status = (RegulationEntitlementGrantStatus)g.Status,
                Source = (RegulationEntitlementOrderSource)g.Source,
                Remark = g.Remark,
                CreateTime = g.CreateTime,
            }).ToList(),
        };
    }

    public async Task<RegulationEntitlementEffectiveDto> GetEffectiveForPlatformAsync()
    {
        var sku = await platformResolver.ResolveDefaultSkuAsync();
        if (sku is null)
        {
            return new RegulationEntitlementEffectiveDto
            {
                CustomerId = 0,
                HasPaidEntitlement = false,
                Scope = "platform",
            };
        }

        var spec = RegulationJsonSerializer.DeserializeEntitlementSpec(sku.EntitlementSpecJson);
        return new RegulationEntitlementEffectiveDto
        {
            CustomerId = 0,
            HasPaidEntitlement = true,
            Scope = "platform",
            SkuId = sku.Id,
            SkuName = sku.Name,
            EntitlementSpec = spec,
            ActiveGrants =
            [
                new RegulationEntitlementGrantDto
                {
                    SkuId = sku.Id,
                    SkuName = sku.Name,
                    EntitlementSpec = spec,
                    Status = RegulationEntitlementGrantStatus.Active,
                    Remark = "平台默认权益（非付费 Grant）",
                },
            ],
        };
    }
}
