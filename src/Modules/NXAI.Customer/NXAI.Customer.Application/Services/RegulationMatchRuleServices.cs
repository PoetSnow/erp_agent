using NXAI.Customer.Application.Contracts.Dtos;
using NXAI.Customer.Application.Contracts.Enums;
using NXAI.Customer.Application.Contracts.Interfaces;
using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Queries;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Application.Services;

public sealed class RegulationMatchRuleService(
    IRegulationMatchRuleRepository repo,
    IRegulationMatchRuleQuery query,
    IRegulationStrategyRepository strategyRepo) : AbstractAppService, IRegulationMatchRuleService
{
    public async Task<ServiceResult<IdDto>> CreateAsync(RegulationMatchRuleCreationDto input)
    {
        input.TrimStringFields();
        if (await strategyRepo.GetAsync(input.StrategyId) is null)
        {
            return Problem(HttpStatusCode.BadRequest, "调理策略不存在");
        }

        var entity = MapToEntity(input, IdGenerater.GetNextId());
        await repo.InsertAsync(entity);
        return new IdDto(entity.Id);
    }

    public async Task<ServiceResult> UpdateAsync(long id, RegulationMatchRuleUpdationDto input)
    {
        var entity = await repo.GetForWriteAsync(id);
        if (entity is null)
        {
            return Problem(HttpStatusCode.NotFound, "匹配规则不存在");
        }

        input.TrimStringFields();
        MapToEntity(input, entity);
        await repo.UpdateAsync(entity);
        return ServiceResult();
    }

    public async Task<ServiceResult> DeleteAsync(long[] ids)
    {
        await repo.DeleteAsync(ids);
        return ServiceResult();
    }

    public async Task<RegulationMatchRuleDto?> GetAsync(long id)
    {
        var entity = await repo.GetAsync(id);
        return entity is null ? null : MapToDto(entity);
    }

    public async Task<PageModelDto<RegulationMatchRuleDto>> GetPagedAsync(RegulationMatchRuleSearchDto input)
    {
        var result = await query.SearchAsync(new RegulationMatchRuleSearchCriteria
        {
            StrategyId = input.StrategyId,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<RegulationMatchRuleDto>(input);
        }

        return new PageModelDto<RegulationMatchRuleDto>(input, result.Items.Select(MapToDto).ToList(), result.Total);
    }

    internal static RegulationMatchRule MapToEntity(RegulationMatchRuleCreationDto input, long id) => new()
    {
        Id = id,
        StrategyId = input.StrategyId,
        Code = input.Code,
        Name = input.Name,
        Priority = input.Priority,
        MatchMode = (int)input.MatchMode,
        ConditionsJson = RegulationJsonSerializer.SerializeConditions(input.Conditions),
        Status = input.Status,
        Remark = input.Remark,
    };

    internal static void MapToEntity(RegulationMatchRuleCreationDto input, RegulationMatchRule entity)
    {
        entity.StrategyId = input.StrategyId;
        entity.Code = input.Code;
        entity.Name = input.Name;
        entity.Priority = input.Priority;
        entity.MatchMode = (int)input.MatchMode;
        entity.ConditionsJson = RegulationJsonSerializer.SerializeConditions(input.Conditions);
        entity.Status = input.Status;
        entity.Remark = input.Remark;
    }

    internal static RegulationMatchRuleDto MapToDto(RegulationMatchRule entity) => new()
    {
        Id = entity.Id,
        StrategyId = entity.StrategyId,
        Code = entity.Code,
        Name = entity.Name,
        Priority = entity.Priority,
        MatchMode = (RegulationMatchRuleMode)entity.MatchMode,
        Conditions = RegulationJsonSerializer.DeserializeConditions(entity.ConditionsJson),
        Status = entity.Status,
        Remark = entity.Remark,
    };
}

public sealed class RegulationRuleOutputService(
    IRegulationRuleOutputRepository repo,
    IRegulationMatchRuleRepository ruleRepo) : AbstractAppService, IRegulationRuleOutputService
{
    public async Task<ServiceResult<IdDto>> CreateAsync(RegulationRuleOutputCreationDto input)
    {
        input.TrimStringFields();
        if (await ruleRepo.GetAsync(input.RuleId) is null)
        {
            return Problem(HttpStatusCode.BadRequest, "匹配规则不存在");
        }

        var entity = MapToEntity(input, IdGenerater.GetNextId());
        await repo.InsertAsync(entity);
        return new IdDto(entity.Id);
    }

    public async Task<ServiceResult> UpdateAsync(long id, RegulationRuleOutputUpdationDto input)
    {
        var entity = await repo.GetForWriteAsync(id);
        if (entity is null)
        {
            return Problem(HttpStatusCode.NotFound, "规则输出不存在");
        }

        input.TrimStringFields();
        MapToEntity(input, entity);
        await repo.UpdateAsync(entity);
        return ServiceResult();
    }

    public async Task<ServiceResult> DeleteAsync(long[] ids)
    {
        await repo.DeleteAsync(ids);
        return ServiceResult();
    }

    public async Task<RegulationRuleOutputDto?> GetAsync(long id)
    {
        var entity = await repo.GetAsync(id);
        return entity is null ? null : MapToDto(entity);
    }

    public async Task<PageModelDto<RegulationRuleOutputDto>> GetPagedAsync(RegulationRuleOutputSearchDto input)
    {
        if (input.RuleId <= 0)
        {
            return new PageModelDto<RegulationRuleOutputDto>(input);
        }

        var items = await repo.ListByRuleIdAsync(input.RuleId);
        var dtos = items.Select(MapToDto).ToList();
        return new PageModelDto<RegulationRuleOutputDto>(input, dtos, dtos.Count);
    }

    internal static RegulationRuleOutput MapToEntity(RegulationRuleOutputCreationDto input, long id) => new()
    {
        Id = id,
        RuleId = input.RuleId,
        ItemType = (int)input.ItemType,
        Title = input.Title,
        Content = input.Content,
        PresetJson = RegulationJsonSerializer.SerializeOutputBinding(input),
        RelatedMaterialId = null,
        SortNo = input.SortNo,
        Status = input.Status,
    };

    internal static void MapToEntity(RegulationRuleOutputCreationDto input, RegulationRuleOutput entity)
    {
        entity.RuleId = input.RuleId;
        entity.ItemType = (int)input.ItemType;
        entity.Title = input.Title;
        entity.Content = input.Content;
        entity.PresetJson = RegulationJsonSerializer.SerializeOutputBinding(input);
        entity.RelatedMaterialId = null;
        entity.SortNo = input.SortNo;
        entity.Status = input.Status;
    }

    internal static RegulationRuleOutputDto MapToDto(RegulationRuleOutput entity)
    {
        var dto = new RegulationRuleOutputDto
        {
            Id = entity.Id,
            RuleId = entity.RuleId,
            ItemType = (RegulationTemplateItemType)entity.ItemType,
            Title = entity.Title,
            Content = entity.Content,
            PresetJson = entity.PresetJson,
            RelatedMaterialId = entity.RelatedMaterialId,
            SortNo = entity.SortNo,
            Status = entity.Status,
        };
        RegulationJsonSerializer.ApplyOutputBinding(dto);
        return dto;
    }
}
