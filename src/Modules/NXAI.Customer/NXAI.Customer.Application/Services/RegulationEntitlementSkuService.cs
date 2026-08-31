using NXAI.Customer.Application.Contracts.Enums;
using NXAI.Customer.Domain.Queries;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Application.Services;

public sealed class RegulationEntitlementSkuService(
    IRegulationEntitlementSkuRepository repo,
    IRegulationEntitlementSkuQuery query,
    RegulationEntitlementPlatformResolver platformResolver) : AbstractAppService, IRegulationEntitlementSkuService
{
    public async Task<ServiceResult<IdDto>> CreateAsync(RegulationEntitlementSkuCreationDto input)
    {
        input.TrimStringFields();
        var problem = await ValidateAsync(input, null);
        if (problem is not null)
        {
            return problem;
        }

        var entity = Mapper.Map<RegulationEntitlementSku>(input);
        entity.Id = IdGenerater.GetNextId();
        entity.EntitlementSpecJson = RegulationJsonSerializer.SerializeEntitlementSpec(input.EntitlementSpec);
        entity.StackPolicy = (int)input.StackPolicy;
        entity.SkuScope = (int)input.SkuScope;
        await repo.InsertAsync(entity);
        return new IdDto(entity.Id);
    }

    public async Task<ServiceResult> UpdateAsync(long id, RegulationEntitlementSkuUpdationDto input)
    {
        var entity = await repo.GetForWriteAsync(id);
        if (entity is null)
        {
            return Problem(HttpStatusCode.NotFound, "Record does not exist");
        }

        input.TrimStringFields();
        input.Code = entity.Code;
        var problem = await ValidateAsync(input, id, entity);
        if (problem is not null)
        {
            return problem;
        }

        entity.Name = input.Name;
        entity.Price = input.Price;
        entity.DurationDays = input.DurationDays;
        entity.EntitlementSpecJson = RegulationJsonSerializer.SerializeEntitlementSpec(input.EntitlementSpec);
        entity.StackPolicy = (int)input.StackPolicy;
        entity.SkuScope = (int)input.SkuScope;
        entity.SortNo = input.SortNo;
        entity.Status = input.Status;
        entity.Remark = input.Remark ?? string.Empty;
        await repo.UpdateAsync(entity);
        return ServiceResult();
    }

    public async Task<ServiceResult> DeleteAsync(long[] ids)
    {
        if (ids.Length == 0)
        {
            return ServiceResult();
        }

        var config = await platformResolver.GetOrCreateConfigAsync();
        if (config.DefaultSkuId is > 0 && ids.Contains(config.DefaultSkuId.Value))
        {
            return Problem(HttpStatusCode.BadRequest, "该收费包已设为平台默认权益，请先更换平台默认配置再删除");
        }

        await repo.DeleteAsync(ids);
        return ServiceResult();
    }

    public async Task<RegulationEntitlementSkuDto?> GetAsync(long id)
    {
        var entity = await repo.GetAsync(id);
        return entity is null ? default : MapSku(entity);
    }

    public async Task<PageModelDto<RegulationEntitlementSkuDto>> GetPagedAsync(RegulationEntitlementSkuSearchDto input)
    {
        input.TrimStringFields();
        var result = await query.SearchAsync(new RegulationEntitlementSkuSearchCriteria
        {
            Keywords = input.Keywords,
            Status = input.Status,
            SkuScope = input.SkuScope.HasValue ? (int)input.SkuScope.Value : null,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<RegulationEntitlementSkuDto>(input);
        }

        var dtos = result.Items.Select(MapSku).ToList();
        return new PageModelDto<RegulationEntitlementSkuDto>(input, dtos, result.Total);
    }

    public async Task<List<RegulationEntitlementSkuDto>> ListEnabledAsync()
    {
        var platform = await ListEnabledForPlatformAsync();
        var customer = await ListEnabledForCustomerAsync();
        return platform.Concat(customer).OrderBy(x => x.SortNo).ThenByDescending(x => x.Id).ToList();
    }

    public async Task<List<RegulationEntitlementSkuDto>> ListEnabledForCustomerAsync()
    {
        var items = await repo.ListEnabledByScopeAsync((int)RegulationEntitlementSkuScope.Customer);
        return items.Select(MapSku).ToList();
    }

    public async Task<List<RegulationEntitlementSkuDto>> ListEnabledForPlatformAsync()
    {
        var items = await repo.ListEnabledByScopeAsync((int)RegulationEntitlementSkuScope.Platform);
        return items.Select(MapSku).ToList();
    }

    public Task<RegulationEntitlementPlatformConfigDto> GetPlatformConfigAsync() =>
        platformResolver.BuildConfigDtoAsync();

    public async Task<ServiceResult> SetPlatformDefaultSkuAsync(RegulationEntitlementPlatformConfigSaveDto input)
    {
        if (input.DefaultSkuId <= 0)
        {
            return Problem(HttpStatusCode.BadRequest, "请选择收费包 SKU");
        }

        var sku = await repo.GetAsync(input.DefaultSkuId);
        if (sku is null || sku.IsDeleted)
        {
            return Problem(HttpStatusCode.NotFound, "收费包不存在");
        }

        if (!sku.Status)
        {
            return Problem(HttpStatusCode.BadRequest, "只能启用已上架的收费包作为平台默认权益");
        }

        if (sku.SkuScope != (int)RegulationEntitlementSkuScope.Platform)
        {
            return Problem(HttpStatusCode.BadRequest, "只能选择「平台专属」收费包作为平台默认权益");
        }

        var config = await platformResolver.GetOrCreateConfigAsync();
        config.DefaultSkuId = sku.Id;
        await platformResolver.SaveConfigAsync(config);
        return ServiceResult();
    }

    private static RegulationEntitlementSkuDto MapSku(RegulationEntitlementSku entity) =>
        new()
        {
            Id = entity.Id,
            Code = entity.Code,
            Name = entity.Name,
            Price = entity.Price,
            DurationDays = entity.DurationDays,
            EntitlementSpec = RegulationJsonSerializer.DeserializeEntitlementSpec(entity.EntitlementSpecJson),
            StackPolicy = (RegulationEntitlementStackPolicy)entity.StackPolicy,
            SkuScope = (RegulationEntitlementSkuScope)entity.SkuScope,
            SortNo = entity.SortNo,
            Status = entity.Status,
            Remark = entity.Remark,
        };

    private async Task<ProblemDetails?> ValidateAsync(
        RegulationEntitlementSkuCreationDto input,
        long? excludeId,
        RegulationEntitlementSku? existing = null)
    {
        if (input.Code.IsNullOrWhiteSpace() || input.Name.IsNullOrWhiteSpace())
        {
            return Problem(HttpStatusCode.BadRequest, "Code and name are required");
        }

        if (input.DurationDays <= 0)
        {
            return Problem(HttpStatusCode.BadRequest, "Duration days must be greater than 0");
        }

        if (input.EntitlementSpec.MaxPoolSizePerCell <= 0 || input.EntitlementSpec.MaxPickCount <= 0)
        {
            return Problem(HttpStatusCode.BadRequest, "Pool size and pick count must be greater than 0");
        }

        if (await repo.ExistsByCodeAsync(input.Code, excludeId))
        {
            return Problem(HttpStatusCode.BadRequest, "This code already exists");
        }

        if (existing is not null && excludeId.HasValue)
        {
            var config = await platformResolver.GetOrCreateConfigAsync();
            if (config.DefaultSkuId == excludeId.Value
                && input.SkuScope != RegulationEntitlementSkuScope.Platform)
            {
                return Problem(HttpStatusCode.BadRequest, "该收费包为平台默认权益，不能改为客户售卖类型");
            }
        }

        return null;
    }
}
