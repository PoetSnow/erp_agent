namespace NXAI.MasterData.Application.Services;

public sealed class AlgorithmConfigService(
    IEfRepository<AlgorithmConfig> repo,
    IEfRepository<AlgorithmProvider> providerRepo,
    IEfRepository<ServiceRegion> regionRepo) : AbstractAppService, IAlgorithmConfigService
{
    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateAsync(AlgorithmConfigCreationDto input)
    {
        input.TrimStringFields();
        var regionProblem = await ValidateRegionAsync(input.ServiceRegionId);
        if (regionProblem is not null)
        {
            return regionProblem;
        }

        var provider = await providerRepo.FetchAsync(x => x.Id == input.AlgorithmProviderId);
        if (provider is null)
        {
            return Problem(HttpStatusCode.BadRequest, "算法 Provider 不存在");
        }

        if (provider.Modality != (int)input.Modality)
        {
            return Problem(HttpStatusCode.BadRequest, "Provider 模态与配置模态不一致");
        }

        if (input.IsActive)
        {
            await EnsureSingleActiveInRegionAndModalityAsync(input.ServiceRegionId, (int)input.Modality, exceptId: null);
        }

        var entity = Mapper.Map<AlgorithmConfig>(input, IdGenerater.GetNextId());
        entity.Modality = (int)input.Modality;
        ApplyProviderSnapshot(entity, provider);
        await repo.InsertAsync(entity);
        return new IdDto(entity.Id);
    }

    /// <inheritdoc />
    public async Task<ServiceResult> UpdateAsync(long id, AlgorithmConfigUpdationDto input)
    {
        var entity = await repo.FetchAsync(x => x.Id == id, noTracking: false);
        if (entity is null)
        {
            return Problem(HttpStatusCode.NotFound, "Record does not exist");
        }

        input.TrimStringFields();
        var regionProblem = await ValidateRegionAsync(input.ServiceRegionId);
        if (regionProblem is not null)
        {
            return regionProblem;
        }

        var provider = await providerRepo.FetchAsync(x => x.Id == input.AlgorithmProviderId);
        if (provider is null)
        {
            return Problem(HttpStatusCode.BadRequest, "算法 Provider 不存在");
        }

        if (provider.Modality != (int)input.Modality)
        {
            return Problem(HttpStatusCode.BadRequest, "Provider 模态与配置模态不一致");
        }

        if (input.IsActive)
        {
            await EnsureSingleActiveInRegionAndModalityAsync(input.ServiceRegionId, (int)input.Modality, exceptId: id);
        }

        Mapper.Map(input, entity);
        entity.Modality = (int)input.Modality;
        ApplyProviderSnapshot(entity, provider);
        await repo.UpdateAsync(entity);
        return ServiceResult();
    }

    /// <inheritdoc />
    public async Task<ServiceResult> DeleteAsync(long[] ids)
    {
        await repo.ExecuteDeleteAsync(x => ids.Contains(x.Id));
        return ServiceResult();
    }

    /// <inheritdoc />
    public async Task<AlgorithmConfigDto?> GetAsync(long id)
    {
        var entity = await repo.FetchAsync(x => x.Id == id);
        return entity is null ? default : Map(entity);
    }

    /// <inheritdoc />
    public async Task<PageModelDto<AlgorithmConfigDto>> GetPagedAsync(AlgorithmConfigSearchDto input)
    {
        input.TrimStringFields();
        Expression<Func<AlgorithmConfig, bool>> expr = x => true;
        if (input.ServiceRegionId.HasValue)
        {
            expr = expr.And(x => x.ServiceRegionId == input.ServiceRegionId.Value);
        }

        if (input.Modality.HasValue)
        {
            expr = expr.And(x => x.Modality == (int)input.Modality.Value);
        }

        if (!input.Keywords.IsNullOrWhiteSpace())
        {
            var keywords = input.Keywords!;
            expr = expr.And(x => x.ProviderCode.Contains(keywords) || x.ProviderName.Contains(keywords));
        }

        var total = await repo.CountAsync(expr);
        if (total == 0)
        {
            return new PageModelDto<AlgorithmConfigDto>(input);
        }

        var entities = await repo
            .Where(expr)
            .OrderByDescending(x => x.IsActive)
            .ThenByDescending(x => x.Id)
            .Skip(input.SkipRows())
            .Take(input.PageSize)
            .ToListAsync();

        return new PageModelDto<AlgorithmConfigDto>(input, entities.Select(Map).ToList(), total);
    }

    /// <inheritdoc />
    public async Task<AlgorithmConfigDto?> GetActiveByRegionAndModalityAsync(long serviceRegionId, AlgorithmModality modality)
    {
        var entity = await repo.Where(x =>
                x.ServiceRegionId == serviceRegionId
                && x.Modality == (int)modality
                && x.IsActive
                && !x.IsDeleted)
            .OrderByDescending(x => x.Id)
            .FirstOrDefaultAsync();

        return entity is null ? null : Map(entity);
    }

    private static AlgorithmConfigDto Map(AlgorithmConfig entity)
    {
        var dto = Mapper.Map<AlgorithmConfigDto>(entity);
        dto.Modality = (AlgorithmModality)entity.Modality;
        return dto;
    }

    private static void ApplyProviderSnapshot(AlgorithmConfig entity, AlgorithmProvider provider)
    {
        entity.ProviderCode = provider.Code;
        entity.ProviderName = provider.Name;
        entity.Endpoint = provider.Endpoint;
        entity.ConfigJson = provider.ConfigJson;
    }

    /// <summary>
    /// 同服务区域 + 同模态下仅允许一条配置生效；启用新配置前停用该范围内的其他 Active 记录。
    /// </summary>
    private Task EnsureSingleActiveInRegionAndModalityAsync(long serviceRegionId, int modality, long? exceptId) =>
        repo.ExecuteUpdateAsync(
            x => x.ServiceRegionId == serviceRegionId
                && x.Modality == modality
                && x.IsActive
                && (!exceptId.HasValue || x.Id != exceptId.Value),
            setters => setters.SetProperty(x => x.IsActive, false));

    private async Task<ProblemDetails?> ValidateRegionAsync(long serviceRegionId)
    {
        if (serviceRegionId <= 0)
        {
            return Problem(HttpStatusCode.BadRequest, "请选择有效的服务区域");
        }

        var exists = await regionRepo.AnyAsync(x => x.Id == serviceRegionId);
        return exists ? null : Problem(HttpStatusCode.BadRequest, "服务区域不存在");
    }
}
