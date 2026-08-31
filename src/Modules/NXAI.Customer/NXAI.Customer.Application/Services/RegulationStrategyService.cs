using NXAI.Customer.Application.Contracts.Dtos;
using NXAI.Customer.Application.Contracts.Enums;
using NXAI.Customer.Application.Contracts.Interfaces;
using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Queries;
using NXAI.Customer.Domain.Repositories;
using NXAI.Customer.Domain.Rules;

namespace NXAI.Customer.Application.Services;

public sealed class RegulationStrategyService(
    IRegulationStrategyRepository repo,
    IRegulationStrategyQuery query,
    IRegulationCustomerContext customerContext) : AbstractAppService, IRegulationStrategyService
{
    public async Task<ServiceResult<IdDto>> CreateAsync(RegulationStrategyCreationDto input)
    {
        input.TrimStringFields();
        await ApplyCustomerScopeAsync(input);

        var scopeProblem = ValidateScope(input);
        if (scopeProblem is not null)
        {
            return scopeProblem;
        }

        var codeProblem = await ValidateCodeUniqueAsync(input.Code, null);
        if (codeProblem is not null)
        {
            return codeProblem;
        }

        var entity = MapToEntity(input, IdGenerater.GetNextId());
        await repo.InsertAsync(entity);
        await EnsureSingleActiveCustomerStrategyAsync(entity);
        return new IdDto(entity.Id);
    }

    public async Task<ServiceResult> UpdateAsync(long id, RegulationStrategyUpdationDto input)
    {
        var entity = await repo.GetForWriteAsync(id);
        if (entity is null)
        {
            return Problem(HttpStatusCode.NotFound, "调理策略不存在");
        }

        input.TrimStringFields();
        await ApplyCustomerScopeAsync(input);

        var scopeProblem = ValidateScope(input);
        if (scopeProblem is not null)
        {
            return scopeProblem;
        }

        var codeProblem = await ValidateCodeUniqueAsync(input.Code, id);
        if (codeProblem is not null)
        {
            return codeProblem;
        }

        MapToEntity(input, entity);
        await repo.UpdateAsync(entity);
        await EnsureSingleActiveCustomerStrategyAsync(entity);
        return ServiceResult();
    }

    public async Task<ServiceResult> DeleteAsync(long[] ids)
    {
        await repo.DeleteAsync(ids);
        return ServiceResult();
    }

    public async Task<RegulationStrategyDto?> GetAsync(long id)
    {
        var entity = await repo.GetAsync(id);
        return entity is null ? null : MapToDto(entity);
    }

    public async Task<PageModelDto<RegulationStrategyDto>> GetPagedAsync(RegulationStrategySearchDto input)
    {
        input.TrimStringFields();
        var result = await query.SearchAsync(new RegulationStrategySearchCriteria
        {
            Keywords = input.Keywords,
            CustomerId = input.CustomerId,
            ScopeType = input.ScopeType,
            PipelineType = input.PipelineType,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<RegulationStrategyDto>(input);
        }

        return new PageModelDto<RegulationStrategyDto>(input, result.Items.Select(MapToDto).ToList(), result.Total);
    }

    private async Task ApplyCustomerScopeAsync(RegulationStrategyCreationDto input)
    {
        input.CustomerId = await customerContext.ResolveCustomerIdForScopeAsync(
            (RegulationTemplateScopeType)input.ScopeType,
            input.CustomerId);
    }

    private static ProblemDetails? ValidateScope(RegulationStrategyCreationDto input)
    {
        var message = RegulationTemplateScopeRules.ValidateScope(
            (int)input.ScopeType,
            input.CustomerId,
            input.IsDefault);
        return message is null ? null : Problem(HttpStatusCode.BadRequest, message);
    }

    private async Task<ProblemDetails?> ValidateCodeUniqueAsync(string code, long? excludeId)
    {
        if (code.IsNullOrWhiteSpace())
        {
            return null;
        }

        var exists = await repo.ExistsByCodeAsync(code, excludeId);
        return exists ? Problem(HttpStatusCode.BadRequest, "策略编码已存在") : null;
    }

    internal static RegulationStrategy MapToEntity(RegulationStrategyCreationDto input, long id)
    {
        var entity = new RegulationStrategy
        {
            Id = id,
            Code = input.Code,
            Name = input.Name,
            ScopeType = (int)input.ScopeType,
            CustomerId = input.CustomerId,
            DeviceModelMaterialId = input.DeviceModelMaterialId,
            PipelineType = (int)input.PipelineType,
            CapabilityConfigJson = RegulationJsonSerializer.SerializeCapability(input.CapabilityConfig),
            LlmConfigJson = RegulationJsonSerializer.SerializeLlm(input.LlmConfig),
            IsActive = input.IsActive,
            IsDefault = input.IsDefault,
            Version = input.Version,
            EffectiveFrom = input.EffectiveFrom,
            EffectiveTo = input.EffectiveTo,
            Status = input.Status,
            Remark = input.Remark,
        };
        NormalizeScopeFields(entity);
        return entity;
    }

    internal static void MapToEntity(RegulationStrategyCreationDto input, RegulationStrategy entity)
    {
        entity.Code = input.Code;
        entity.Name = input.Name;
        entity.ScopeType = (int)input.ScopeType;
        entity.CustomerId = input.CustomerId;
        entity.DeviceModelMaterialId = input.DeviceModelMaterialId;
        entity.PipelineType = (int)input.PipelineType;
        entity.CapabilityConfigJson = RegulationJsonSerializer.SerializeCapability(input.CapabilityConfig);
        entity.LlmConfigJson = RegulationJsonSerializer.SerializeLlm(input.LlmConfig);
        entity.IsActive = input.IsActive;
        entity.IsDefault = input.IsDefault;
        entity.Version = input.Version;
        entity.EffectiveFrom = input.EffectiveFrom;
        entity.EffectiveTo = input.EffectiveTo;
        entity.Status = input.Status;
        entity.Remark = input.Remark;
        NormalizeScopeFields(entity);
    }

    internal static RegulationStrategyDto MapToDto(RegulationStrategy entity) => new()
    {
        Id = entity.Id,
        Code = entity.Code,
        Name = entity.Name,
        ScopeType = (RegulationTemplateScopeType)entity.ScopeType,
        CustomerId = entity.CustomerId,
        DeviceModelMaterialId = entity.DeviceModelMaterialId,
        PipelineType = (RegulationPipelineType)entity.PipelineType,
        CapabilityConfig = RegulationJsonSerializer.DeserializeCapability(entity.CapabilityConfigJson),
        LlmConfig = RegulationJsonSerializer.DeserializeLlm(entity.LlmConfigJson),
        IsActive = entity.IsActive,
        IsDefault = entity.IsDefault,
        Version = entity.Version,
        EffectiveFrom = entity.EffectiveFrom,
        EffectiveTo = entity.EffectiveTo,
        Status = entity.Status,
        Remark = entity.Remark,
    };

    private async Task EnsureSingleActiveCustomerStrategyAsync(RegulationStrategy entity)
    {
        if (!entity.IsActive
            || entity.ScopeType != RegulationTemplateScopeTypes.Customer
            || !entity.CustomerId.HasValue)
        {
            return;
        }

        await repo.DeactivateOtherCustomerStrategiesAsync(entity.CustomerId.Value, entity.Id);
    }

    private static void NormalizeScopeFields(RegulationStrategy entity)
    {
        if (entity.ScopeType == RegulationTemplateScopeTypes.Global)
        {
            entity.CustomerId = null;
        }
    }
}
