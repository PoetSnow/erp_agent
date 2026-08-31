using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Application.Services;

public sealed class LlmPromptService(
    ILlmPromptRepository promptRepo,
    ILlmPlatformConfigRepository platformRepo,
    ILlmPromptCustomerBindingRepository bindingRepo,
    ILlmPromptQuery query,
    ICustomerRepository customerRepo) : AbstractAppService, ILlmPromptService, ILlmPromptSnapshotResolver
{
    public async Task<ServiceResult<IdDto>> CreateAsync(LlmPromptCreationDto input)
    {
        input.TrimStringFields();
        var problem = await ValidateAsync(input);
        if (problem is not null)
        {
            return problem;
        }

        var entity = MapCreate(input);
        entity.Id = IdGenerater.GetNextId();
        await promptRepo.InsertAsync(entity);
        return new IdDto(entity.Id);
    }

    public async Task<ServiceResult> UpdateAsync(long id, LlmPromptUpdationDto input)
    {
        var entity = await promptRepo.GetForWriteAsync(id);
        if (entity is null || entity.IsDeleted)
        {
            return Problem(HttpStatusCode.NotFound, "提示词不存在");
        }

        input.TrimStringFields();
        var problem = await ValidateAsync(input, id);
        if (problem is not null)
        {
            return problem;
        }

        Apply(entity, input);
        await promptRepo.UpdateAsync(entity);
        return ServiceResult();
    }

    public async Task<ServiceResult> DeleteAsync(long[] ids)
    {
        if (ids is null || ids.Length == 0)
        {
            return Problem(HttpStatusCode.BadRequest, "请选择要删除的提示词");
        }

        var platform = await platformRepo.GetOrCreateAsync();
        if (platform.DefaultPromptId is long def && ids.Contains(def))
        {
            return Problem(HttpStatusCode.BadRequest, "不能删除当前平台默认提示词，请先更换默认");
        }

        await promptRepo.DeleteAsync(ids);
        return ServiceResult();
    }

    public async Task<LlmPromptDto?> GetAsync(long id)
    {
        var entity = await promptRepo.GetAsync(id);
        return entity is null || entity.IsDeleted ? null : MapDto(entity);
    }

    public async Task<PageModelDto<LlmPromptDto>> GetPagedAsync(LlmPromptSearchDto input)
    {
        var (items, total) = await query.SearchAsync(
            input.Keywords, input.BusinessDomain, input.Status, input.PageIndex, input.PageSize);
        if (total == 0)
        {
            return new PageModelDto<LlmPromptDto>(input);
        }

        return new PageModelDto<LlmPromptDto>(input, items.Select(MapDto).ToList(), total);
    }

    public async Task<List<LlmPromptDto>> ListEnabledAsync()
    {
        var items = await promptRepo.ListEnabledAsync();
        return items.Select(MapDto).ToList();
    }

    public async Task<LlmPromptPlatformDefaultDto> GetPlatformDefaultAsync()
    {
        var cfg = await platformRepo.GetOrCreateAsync();
        var dto = new LlmPromptPlatformDefaultDto { DefaultPromptId = cfg.DefaultPromptId };
        if (cfg.DefaultPromptId is long id)
        {
            var prompt = await promptRepo.GetAsync(id);
            if (prompt is not null && !prompt.IsDeleted)
            {
                dto.PromptCode = prompt.Code;
                dto.PromptName = prompt.Name;
                dto.BusinessDomain = prompt.BusinessDomain;
            }
        }

        return dto;
    }

    public async Task<ServiceResult> SetPlatformDefaultAsync(LlmPromptPlatformDefaultSetDto input)
    {
        if (input.DefaultPromptId <= 0)
        {
            return Problem(HttpStatusCode.BadRequest, "请选择提示词");
        }

        var prompt = await promptRepo.GetAsync(input.DefaultPromptId);
        if (prompt is null || prompt.IsDeleted || !prompt.Status)
        {
            return Problem(HttpStatusCode.BadRequest, "提示词不存在或未启用");
        }

        var cfg = await platformRepo.GetOrCreateAsync();
        cfg.DefaultPromptId = prompt.Id;
        cfg.ModifyTime = DateTime.UtcNow;
        await platformRepo.UpdateAsync(cfg);
        return ServiceResult();
    }

    public async Task<PageModelDto<LlmPromptCustomerBindingDto>> GetBindingsPagedAsync(LlmPromptCustomerBindingSearchDto input)
    {
        var (items, total) = await query.SearchBindingsAsync(
            input.CustomerId, input.PromptId, input.Status, input.PageIndex, input.PageSize);
        if (total == 0)
        {
            return new PageModelDto<LlmPromptCustomerBindingDto>(input);
        }

        var dtos = new List<LlmPromptCustomerBindingDto>(items.Count);
        foreach (var b in items)
        {
            var p = await promptRepo.GetAsync(b.PromptId);
            var c = await customerRepo.GetAsync(b.CustomerId);
            dtos.Add(new LlmPromptCustomerBindingDto
            {
                Id = b.Id,
                CustomerId = b.CustomerId,
                CustomerName = c?.Name,
                PromptId = b.PromptId,
                PromptCode = p?.Code,
                PromptName = p?.Name,
                BusinessDomain = p?.BusinessDomain,
                Status = b.Status,
                EffectiveFrom = b.EffectiveFrom,
                ExpireAt = b.ExpireAt,
                Remark = b.Remark,
            });
        }

        return new PageModelDto<LlmPromptCustomerBindingDto>(input, dtos, total);
    }

    public async Task<ServiceResult<IdDto>> BindCustomerAsync(LlmPromptCustomerBindingCreationDto input)
    {
        if (input.CustomerId <= 0)
        {
            return Problem(HttpStatusCode.BadRequest, "请选择客户");
        }

        if (!await customerRepo.ExistsAsync(input.CustomerId))
        {
            return Problem(HttpStatusCode.NotFound, "客户不存在");
        }

        var prompt = await promptRepo.GetAsync(input.PromptId);
        if (prompt is null || prompt.IsDeleted || !prompt.Status)
        {
            return Problem(HttpStatusCode.BadRequest, "提示词不存在或未启用");
        }

        var existing = await bindingRepo.GetActiveByCustomerAsync(input.CustomerId);
        if (existing is not null)
        {
            existing.Status = 2;
            if (string.IsNullOrWhiteSpace(existing.Remark))
            {
                existing.Remark = "被新绑定替换";
            }

            await bindingRepo.UpdateAsync(existing);
        }

        var entity = new LlmPromptCustomerBinding
        {
            Id = IdGenerater.GetNextId(),
            CustomerId = input.CustomerId,
            PromptId = prompt.Id,
            Status = 1,
            EffectiveFrom = input.EffectiveFrom ?? DateTime.UtcNow,
            ExpireAt = input.ExpireAt,
            Remark = (input.Remark ?? string.Empty).Trim(),
        };
        await bindingRepo.InsertAsync(entity);
        return new IdDto(entity.Id);
    }

    public async Task<ServiceResult> RevokeBindingAsync(long id)
    {
        var entity = await bindingRepo.GetForWriteAsync(id);
        if (entity is null)
        {
            return Problem(HttpStatusCode.NotFound, "绑定不存在");
        }

        entity.Status = 2;
        await bindingRepo.UpdateAsync(entity);
        return ServiceResult();
    }

    public async Task<LlmPromptEffectiveDto> GetEffectiveAsync(long? customerId)
    {
        var resolved = await ResolveWithIdAsync(customerId);
        if (resolved is null)
        {
            return new LlmPromptEffectiveDto
            {
                CustomerId = customerId,
                HasBinding = false,
                Scope = "none",
            };
        }

        var (snapshot, promptId) = resolved.Value;
        return new LlmPromptEffectiveDto
        {
            CustomerId = customerId,
            HasBinding = snapshot.Source == "customer",
            Scope = snapshot.Source,
            PromptId = promptId,
            PromptCode = snapshot.Code,
            PromptName = snapshot.Name,
            BusinessDomain = snapshot.BusinessDomain,
            SystemPrompt = snapshot.SystemPrompt,
            UserPromptTemplate = snapshot.UserPromptTemplate,
        };
    }

    public async Task<RegulationSnapshotLlmPromptDto?> ResolveForSnapshotAsync(
        long? customerId,
        CancellationToken cancellationToken = default)
    {
        var resolved = await ResolveWithIdAsync(customerId, cancellationToken);
        return resolved?.Snapshot;
    }

    private static RegulationSnapshotLlmPromptDto MapSnapshot(LlmPrompt prompt, string source) =>
        new()
        {
            Code = prompt.Code,
            Name = prompt.Name,
            BusinessDomain = prompt.BusinessDomain,
            SystemPrompt = prompt.SystemPrompt,
            UserPromptTemplate = prompt.UserPromptTemplate,
            Source = source,
        };

    // keep ResolveForSnapshot mapping; GetEffective needs PromptId
    private async Task<(RegulationSnapshotLlmPromptDto Snapshot, long PromptId)?> ResolveWithIdAsync(
        long? customerId,
        CancellationToken cancellationToken = default)
    {
        if (customerId is > 0)
        {
            var binding = await bindingRepo.GetActiveByCustomerAsync(customerId.Value, cancellationToken);
            if (binding is not null)
            {
                var prompt = await promptRepo.GetAsync(binding.PromptId, cancellationToken);
                if (prompt is not null && !prompt.IsDeleted && prompt.Status)
                {
                    return (MapSnapshot(prompt, "customer"), prompt.Id);
                }
            }
        }

        var cfg = await platformRepo.GetOrCreateAsync(cancellationToken);
        if (cfg.DefaultPromptId is long pid)
        {
            var prompt = await promptRepo.GetAsync(pid, cancellationToken);
            if (prompt is not null && !prompt.IsDeleted && prompt.Status)
            {
                return (MapSnapshot(prompt, "platform"), prompt.Id);
            }
        }

        return null;
    }

    private async Task<ProblemDetails?> ValidateAsync(LlmPromptCreationDto input, long? excludeId = null)
    {
        if (input.Code.IsNullOrWhiteSpace())
        {
            return Problem(HttpStatusCode.BadRequest, "编码不能为空");
        }

        if (input.Code.Trim().Length > LlmPrompt.Code_MaxLength)
        {
            return Problem(HttpStatusCode.BadRequest, $"编码最长 {LlmPrompt.Code_MaxLength}");
        }

        if (input.Name.IsNullOrWhiteSpace())
        {
            return Problem(HttpStatusCode.BadRequest, "名称不能为空");
        }

        if (input.BusinessDomain.IsNullOrWhiteSpace())
        {
            return Problem(HttpStatusCode.BadRequest, "营业域不能为空");
        }

        if (input.SystemPrompt.IsNullOrWhiteSpace())
        {
            return Problem(HttpStatusCode.BadRequest, "系统提示词不能为空");
        }

        if (input.UserPromptTemplate.IsNullOrWhiteSpace())
        {
            return Problem(HttpStatusCode.BadRequest, "用户提示词模板不能为空");
        }

        if (await promptRepo.ExistsByCodeAsync(input.Code.Trim(), excludeId))
        {
            return Problem(HttpStatusCode.BadRequest, "编码已存在");
        }

        return null;
    }

    private static LlmPrompt MapCreate(LlmPromptCreationDto input)
    {
        var entity = new LlmPrompt();
        Apply(entity, input);
        return entity;
    }

    private static void Apply(LlmPrompt entity, LlmPromptCreationDto input)
    {
        entity.Code = input.Code.Trim();
        entity.Name = input.Name.Trim();
        entity.BusinessDomain = input.BusinessDomain.Trim();
        entity.SystemPrompt = input.SystemPrompt.Trim();
        entity.UserPromptTemplate = input.UserPromptTemplate.Trim();
        entity.SortNo = input.SortNo;
        entity.Status = input.Status;
        entity.Remark = (input.Remark ?? string.Empty).Trim();
    }

    private static LlmPromptDto MapDto(LlmPrompt entity) =>
        new()
        {
            Id = entity.Id,
            Code = entity.Code,
            Name = entity.Name,
            BusinessDomain = entity.BusinessDomain,
            SystemPrompt = entity.SystemPrompt,
            UserPromptTemplate = entity.UserPromptTemplate,
            SortNo = entity.SortNo,
            Status = entity.Status,
            Remark = entity.Remark,
        };
}
