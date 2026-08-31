namespace NXAI.MasterData.Application.Services;

public sealed class AsrConfigService(
    IEfRepository<AsrConfig> repo,
    IEfRepository<ServiceRegion> regionRepo) : AbstractAppService, IAsrConfigService
{
    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateAsync(AsrConfigCreationDto input)
    {
        input.TrimStringFields();
        var regionProblem = await ValidateRegionAsync(input.ServiceRegionId);
        if (regionProblem is not null)
        {
            return regionProblem;
        }

        if (input.IsActive)
        {
            await DeactivateOthersAsync(input.ServiceRegionId, null);
        }

        var entity = Mapper.Map<AsrConfig>(input, IdGenerater.GetNextId());
        await repo.InsertAsync(entity);
        return new IdDto(entity.Id);
    }

    /// <inheritdoc />
    public async Task<ServiceResult> UpdateAsync(long id, AsrConfigUpdationDto input)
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

        if (input.IsActive)
        {
            await DeactivateOthersAsync(input.ServiceRegionId, id);
        }

        Mapper.Map(input, entity);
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
    public async Task<AsrConfigDto?> GetAsync(long id)
    {
        var entity = await repo.FetchAsync(x => x.Id == id);
        return entity is null ? default : Mapper.Map<AsrConfigDto>(entity);
    }

    /// <inheritdoc />
    public async Task<PageModelDto<AsrConfigDto>> GetPagedAsync(AsrConfigSearchDto input)
    {
        input.TrimStringFields();
        Expression<Func<AsrConfig, bool>> expr = x => true;
        if (input.ServiceRegionId.HasValue)
        {
            expr = expr.And(x => x.ServiceRegionId == input.ServiceRegionId.Value);
        }

        if (!input.Keywords.IsNullOrWhiteSpace())
        {
            var keywords = input.Keywords!;
            expr = expr.And(x => x.Name.Contains(keywords) || x.WssUrl.Contains(keywords));
        }

        var total = await repo.CountAsync(expr);
        if (total == 0)
        {
            return new PageModelDto<AsrConfigDto>(input);
        }

        var entities = await repo
            .Where(expr)
            .OrderByDescending(x => x.IsActive)
            .ThenByDescending(x => x.Id)
            .Skip(input.SkipRows())
            .Take(input.PageSize)
            .ToListAsync();

        var dtos = Mapper.Map<List<AsrConfigDto>>(entities);
        return new PageModelDto<AsrConfigDto>(input, dtos, total);
    }

    private Task DeactivateOthersAsync(long serviceRegionId, long? exceptId) =>
        repo.ExecuteUpdateAsync(
            x => x.ServiceRegionId == serviceRegionId
                && x.IsActive
                && (!exceptId.HasValue || x.Id != exceptId.Value),
            setters => setters.SetProperty(x => x.IsActive, false));

    private async Task<ProblemDetails?> ValidateRegionAsync(long serviceRegionId)
    {
        var exists = await regionRepo.AnyAsync(x => x.Id == serviceRegionId);
        return exists ? null : Problem(HttpStatusCode.BadRequest, "服务区域不存在");
    }
}
