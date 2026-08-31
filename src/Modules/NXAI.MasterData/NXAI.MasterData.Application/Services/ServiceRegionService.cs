namespace NXAI.MasterData.Application.Services;

public sealed class ServiceRegionService(IEfRepository<ServiceRegion> repo) : AbstractAppService, IServiceRegionService
{
    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateAsync(ServiceRegionCreationDto input)
    {
        input.TrimStringFields();
        var codeProblem = await ValidateCodeUniqueAsync(input.Code, null);
        if (codeProblem is not null)
        {
            return codeProblem;
        }

        if (input.IsDefault)
        {
            await ClearOtherDefaultsAsync(null);
        }

        var entity = Mapper.Map<ServiceRegion>(input, IdGenerater.GetNextId());
        await repo.InsertAsync(entity);
        return new IdDto(entity.Id);
    }

    /// <inheritdoc />
    public async Task<ServiceResult> UpdateAsync(long id, ServiceRegionUpdationDto input)
    {
        var entity = await repo.FetchAsync(x => x.Id == id, noTracking: false);
        if (entity is null)
        {
            return Problem(HttpStatusCode.NotFound, "Record does not exist");
        }

        input.TrimStringFields();
        var codeProblem = await ValidateCodeUniqueAsync(input.Code, id);
        if (codeProblem is not null)
        {
            return codeProblem;
        }

        if (input.IsDefault)
        {
            await ClearOtherDefaultsAsync(id);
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
    public async Task<ServiceRegionDto?> GetAsync(long id)
    {
        var entity = await repo.FetchAsync(x => x.Id == id);
        return entity is null ? default : Mapper.Map<ServiceRegionDto>(entity);
    }

    /// <inheritdoc />
    public async Task<ServiceRegionDto?> GetDefaultAsync()
    {
        var entity = await repo.FetchAsync(x => x.IsDefault && x.Status);
        return entity is null ? default : Mapper.Map<ServiceRegionDto>(entity);
    }

    /// <inheritdoc />
    public async Task<PageModelDto<ServiceRegionDto>> GetPagedAsync(SearchPagedDto input)
    {
        input.TrimStringFields();
        var whereExpr = BuildKeywordPredicate(input);

        var total = await repo.CountAsync(whereExpr);
        if (total == 0)
        {
            return new PageModelDto<ServiceRegionDto>(input);
        }

        var entities = await repo
            .Where(whereExpr)
            .OrderByDescending(x => x.IsDefault)
            .ThenByDescending(x => x.Id)
            .Skip(input.SkipRows())
            .Take(input.PageSize)
            .ToListAsync();

        var dtos = Mapper.Map<List<ServiceRegionDto>>(entities);
        return new PageModelDto<ServiceRegionDto>(input, dtos, total);
    }

    private async Task ClearOtherDefaultsAsync(long? exceptId)
    {
        var defaults = await repo
            .Where(x => x.IsDefault && (!exceptId.HasValue || x.Id != exceptId.Value))
            .ToListAsync();

        foreach (var item in defaults)
        {
            item.IsDefault = false;
            await repo.UpdateAsync(item);
        }
    }

    private async Task<ProblemDetails?> ValidateCodeUniqueAsync(string code, long? exceptId)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return Problem(HttpStatusCode.BadRequest, "区域编码不能为空");
        }

        var trimmed = code.Trim();
        var exists = await repo.AnyAsync(x => x.Code == trimmed && (!exceptId.HasValue || x.Id != exceptId.Value));
        return exists ? Problem(HttpStatusCode.BadRequest, "区域编码已存在") : null;
    }

    private static Expression<Func<ServiceRegion, bool>> BuildKeywordPredicate(SearchPagedDto input)
    {
        if (input.Keywords.IsNullOrWhiteSpace())
        {
            return x => true;
        }

        var keywords = input.Keywords!;
        return x => x.Code.Contains(keywords) || x.Name.Contains(keywords);
    }
}
