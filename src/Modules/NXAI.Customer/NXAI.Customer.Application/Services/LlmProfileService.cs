using Microsoft.Extensions.Options;
using NXAI.Customer.Application.Contracts.Options;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Application.Services;

public sealed class LlmProfileService(
    ILlmProfileRepository profileRepo,
    ILlmPlatformConfigRepository platformRepo,
    ILlmCustomerBindingRepository bindingRepo,
    ILlmProfileQuery query,
    ICustomerRepository customerRepo,
    IBrainRegulationConfigClient brainClient,
    IOptions<NXAIBrainOptions> brainOptions) : AbstractAppService, ILlmProfileService
{
    public async Task<ServiceResult<IdDto>> CreateAsync(LlmProfileCreationDto input)
    {
        input.TrimStringFields();
        var problem = await ValidateProfileAsync(input);
        if (problem is not null)
        {
            return problem;
        }

        var entity = MapCreate(input);
        entity.Id = IdGenerater.GetNextId();
        await profileRepo.InsertAsync(entity);

        var pushProblem = await PushToBrainAsync(entity);
        if (pushProblem is not null)
        {
            return pushProblem;
        }

        return new IdDto(entity.Id);
    }

    public async Task<ServiceResult> UpdateAsync(long id, LlmProfileUpdationDto input)
    {
        var entity = await profileRepo.GetForWriteAsync(id);
        if (entity is null || entity.IsDeleted)
        {
            return Problem(HttpStatusCode.NotFound, "模型不存在");
        }

        input.TrimStringFields();
        var problem = await ValidateProfileAsync(input, id);
        if (problem is not null)
        {
            return problem;
        }

        Apply(entity, input);
        await profileRepo.UpdateAsync(entity);

        var pushProblem = await PushToBrainAsync(entity);
        if (pushProblem is not null)
        {
            return pushProblem;
        }

        return ServiceResult();
    }

    public async Task<ServiceResult> DeleteAsync(long[] ids)
    {
        if (ids is null || ids.Length == 0)
        {
            return Problem(HttpStatusCode.BadRequest, "请选择要删除的模型");
        }

        var platform = await platformRepo.GetOrCreateAsync();
        if (platform.DefaultProfileId is long def && ids.Contains(def))
        {
            return Problem(HttpStatusCode.BadRequest, "不能删除当前平台默认模型，请先更换默认");
        }

        await profileRepo.DeleteAsync(ids);
        return ServiceResult();
    }

    public async Task<LlmProfileDto?> GetAsync(long id)
    {
        var entity = await profileRepo.GetAsync(id);
        return entity is null || entity.IsDeleted ? null : MapDto(entity);
    }

    public async Task<PageModelDto<LlmProfileDto>> GetPagedAsync(LlmProfileSearchDto input)
    {
        var (items, total) = await query.SearchAsync(input.Keywords, input.Status, input.PageIndex, input.PageSize);
        if (total == 0)
        {
            return new PageModelDto<LlmProfileDto>(input);
        }

        return new PageModelDto<LlmProfileDto>(input, items.Select(MapDto).ToList(), total);
    }

    public async Task<List<LlmProfileDto>> ListEnabledAsync()
    {
        var items = await profileRepo.ListEnabledAsync();
        return items.Select(MapDto).ToList();
    }

    public async Task<LlmPlatformConfigDto> GetPlatformConfigAsync()
    {
        var cfg = await platformRepo.GetOrCreateAsync();
        var dto = new LlmPlatformConfigDto { DefaultProfileId = cfg.DefaultProfileId };
        if (cfg.DefaultProfileId is long id)
        {
            var profile = await profileRepo.GetAsync(id);
            if (profile is not null && !profile.IsDeleted)
            {
                dto.DefaultProfileCode = profile.Code;
                dto.DefaultProfileName = profile.Name;
                dto.Endpoint = profile.Endpoint;
                dto.ModelName = profile.ModelName;
            }
        }

        return dto;
    }

    public async Task<ServiceResult> SetPlatformConfigAsync(LlmPlatformConfigSetDto input)
    {
        if (input.DefaultProfileId <= 0)
        {
            return Problem(HttpStatusCode.BadRequest, "请选择模型");
        }

        var profile = await profileRepo.GetAsync(input.DefaultProfileId);
        if (profile is null || profile.IsDeleted || !profile.Status)
        {
            return Problem(HttpStatusCode.BadRequest, "模型不存在或未启用");
        }

        var cfg = await platformRepo.GetOrCreateAsync();
        cfg.DefaultProfileId = profile.Id;
        cfg.ModifyTime = DateTime.UtcNow;
        await platformRepo.UpdateAsync(cfg);

        var pushProblem = await PushToBrainAsync(profile, isDefault: true);
        if (pushProblem is not null)
        {
            return pushProblem;
        }

        return ServiceResult();
    }

    public async Task<PageModelDto<LlmCustomerBindingDto>> GetBindingsPagedAsync(LlmCustomerBindingSearchDto input)
    {
        var (items, total) = await query.SearchBindingsAsync(input.CustomerId, input.ProfileId, input.Status, input.PageIndex, input.PageSize);
        if (total == 0)
        {
            return new PageModelDto<LlmCustomerBindingDto>(input);
        }

        var dtos = new List<LlmCustomerBindingDto>(items.Count);
        foreach (var b in items)
        {
            var p = await profileRepo.GetAsync(b.ProfileId);
            var c = await customerRepo.GetAsync(b.CustomerId);
            dtos.Add(new LlmCustomerBindingDto
            {
                Id = b.Id,
                CustomerId = b.CustomerId,
                CustomerName = c?.Name,
                ProfileId = b.ProfileId,
                ProfileCode = p?.Code,
                ProfileName = p?.Name,
                Endpoint = p?.Endpoint,
                Status = b.Status,
                EffectiveFrom = b.EffectiveFrom,
                ExpireAt = b.ExpireAt,
                Remark = b.Remark,
            });
        }

        return new PageModelDto<LlmCustomerBindingDto>(input, dtos, total);
    }

    public async Task<ServiceResult<IdDto>> BindCustomerAsync(LlmCustomerBindingCreationDto input)
    {
        if (input.CustomerId <= 0)
        {
            return Problem(HttpStatusCode.BadRequest, "请选择客户");
        }

        if (!await customerRepo.ExistsAsync(input.CustomerId))
        {
            return Problem(HttpStatusCode.NotFound, "客户不存在");
        }

        var profile = await profileRepo.GetAsync(input.ProfileId);
        if (profile is null || profile.IsDeleted || !profile.Status)
        {
            return Problem(HttpStatusCode.BadRequest, "模型不存在或未启用");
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

        var entity = new LlmCustomerBinding
        {
            Id = IdGenerater.GetNextId(),
            CustomerId = input.CustomerId,
            ProfileId = profile.Id,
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

    public async Task<LlmEffectiveDto> GetEffectiveAsync(long? customerId)
    {
        if (customerId is > 0)
        {
            var binding = await bindingRepo.GetActiveByCustomerAsync(customerId.Value);
            if (binding is not null)
            {
                var profile = await profileRepo.GetAsync(binding.ProfileId);
                if (profile is not null && !profile.IsDeleted && profile.Status)
                {
                    return MapEffective(customerId, true, "customer", profile);
                }
            }
        }

        var cfg = await platformRepo.GetOrCreateAsync();
        if (cfg.DefaultProfileId is long pid)
        {
            var profile = await profileRepo.GetAsync(pid);
            if (profile is not null && !profile.IsDeleted && profile.Status)
            {
                return MapEffective(customerId, false, "platform", profile);
            }
        }

        return new LlmEffectiveDto
        {
            CustomerId = customerId,
            HasBinding = false,
            Scope = "none",
        };
    }

    private static LlmEffectiveDto MapEffective(long? customerId, bool hasBinding, string scope, LlmProfile profile) =>
        new()
        {
            CustomerId = customerId,
            HasBinding = hasBinding,
            Scope = scope,
            ProfileId = profile.Id,
            ProfileCode = profile.Code,
            ProfileName = profile.Name,
            ProviderCode = profile.ProviderCode,
            ModelName = profile.ModelName,
            Endpoint = profile.Endpoint,
            ConfigJson = profile.ConfigJson,
        };

    private async Task<ProblemDetails?> PushToBrainAsync(LlmProfile entity, bool? isDefault = null)
    {
        if (string.IsNullOrWhiteSpace(brainOptions.Value.BaseUrl))
        {
            // 未配置 Brain 时仅写中央库，方便本地先配模型
            return null;
        }

        var platform = await platformRepo.GetOrCreateAsync();
        var markDefault = isDefault ?? (platform.DefaultProfileId == entity.Id);

        var (ok, error) = await brainClient.PushLlmProfileAsync(new LlmProfileBrainPushDto
        {
            Id = entity.Id,
            Code = entity.Code,
            Name = entity.Name,
            ProviderCode = entity.ProviderCode,
            ModelName = entity.ModelName,
            Endpoint = entity.Endpoint,
            ConfigJson = entity.ConfigJson,
            SecretRef = entity.SecretRef,
            Enabled = entity.Status,
            IsDefault = markDefault,
            Remark = entity.Remark,
        });

        if (ok)
        {
            return null;
        }

        return Problem(
            HttpStatusCode.BadGateway,
            $"中央库已保存，但同步 AI 大脑失败：{error}。请检查 NXAI:Brain:BaseUrl / Brain 服务后重新保存。");
    }

    private async Task<ProblemDetails?> ValidateProfileAsync(LlmProfileCreationDto input, long? excludeId = null)
    {
        if (input.Code.IsNullOrWhiteSpace())
        {
            return Problem(HttpStatusCode.BadRequest, "编码不能为空");
        }

        if (input.Code.Trim().Length > LlmProfile.Code_MaxLength)
        {
            return Problem(HttpStatusCode.BadRequest, $"编码最长 {LlmProfile.Code_MaxLength}");
        }

        if (input.Name.IsNullOrWhiteSpace())
        {
            return Problem(HttpStatusCode.BadRequest, "名称不能为空");
        }

        if (await profileRepo.ExistsByCodeAsync(input.Code.Trim(), excludeId))
        {
            return Problem(HttpStatusCode.BadRequest, "编码已存在");
        }

        return null;
    }

    private static LlmProfile MapCreate(LlmProfileCreationDto input)
    {
        var entity = new LlmProfile();
        Apply(entity, input);
        return entity;
    }

    private static void Apply(LlmProfile entity, LlmProfileCreationDto input)
    {
        entity.Code = input.Code.Trim();
        entity.Name = input.Name.Trim();
        entity.ProviderCode = (input.ProviderCode ?? string.Empty).Trim();
        entity.ModelName = (input.ModelName ?? string.Empty).Trim();
        entity.Endpoint = (input.Endpoint ?? string.Empty).Trim();
        entity.ConfigJson = string.IsNullOrWhiteSpace(input.ConfigJson) ? "{}" : input.ConfigJson.Trim();
        entity.SecretRef = (input.SecretRef ?? string.Empty).Trim();
        entity.SortNo = input.SortNo;
        entity.Status = input.Status;
        entity.Remark = (input.Remark ?? string.Empty).Trim();
    }

    private static LlmProfileDto MapDto(LlmProfile entity) =>
        new()
        {
            Id = entity.Id,
            Code = entity.Code,
            Name = entity.Name,
            ProviderCode = entity.ProviderCode,
            ModelName = entity.ModelName,
            Endpoint = entity.Endpoint,
            ConfigJson = entity.ConfigJson,
            SecretRef = entity.SecretRef,
            SortNo = entity.SortNo,
            Status = entity.Status,
            Remark = entity.Remark,
        };
}
