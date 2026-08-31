namespace NXAI.MasterData.Application.Services;

public sealed class AlgorithmProviderService(IEfRepository<AlgorithmProvider> repo) : AbstractAppService, IAlgorithmProviderService
{
    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateAsync(AlgorithmProviderCreationDto input)
    {
        input.TrimStringFields();
        var codeProblem = await ValidateCodeUniqueAsync(input.Code, null);
        if (codeProblem is not null)
        {
            return codeProblem;
        }

        var entity = Mapper.Map<AlgorithmProvider>(input, IdGenerater.GetNextId());
        entity.Modality = (int)input.Modality;
        await repo.InsertAsync(entity);
        return new IdDto(entity.Id);
    }

    /// <inheritdoc />
    public async Task<ServiceResult> UpdateAsync(long id, AlgorithmProviderUpdationDto input)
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

        Mapper.Map(input, entity);
        entity.Modality = (int)input.Modality;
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
    public async Task<AlgorithmProviderDto?> GetAsync(long id)
    {
        var entity = await repo.FetchAsync(x => x.Id == id);
        return entity is null ? default : Map(entity);
    }

    /// <inheritdoc />
    public async Task<PageModelDto<AlgorithmProviderDto>> GetPagedAsync(SearchPagedDto input)
    {
        input.TrimStringFields();
        var whereExpr = BuildKeywordPredicate(input);

        var total = await repo.CountAsync(whereExpr);
        if (total == 0)
        {
            return new PageModelDto<AlgorithmProviderDto>(input);
        }

        var entities = await repo
            .Where(whereExpr)
            .OrderByDescending(x => x.Id)
            .Skip(input.SkipRows())
            .Take(input.PageSize)
            .ToListAsync();

        return new PageModelDto<AlgorithmProviderDto>(input, entities.Select(Map).ToList(), total);
    }

    private static AlgorithmProviderDto Map(AlgorithmProvider entity)
    {
        var dto = Mapper.Map<AlgorithmProviderDto>(entity);
        dto.Modality = (AlgorithmModality)entity.Modality;
        return dto;
    }

    private async Task<ProblemDetails?> ValidateCodeUniqueAsync(string code, long? exceptId)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return Problem(HttpStatusCode.BadRequest, "Provider 编码不能为空");
        }

        var trimmed = code.Trim();
        var exists = await repo.AnyAsync(x => x.Code == trimmed && (!exceptId.HasValue || x.Id != exceptId.Value));
        return exists ? Problem(HttpStatusCode.BadRequest, "Provider 编码已存在") : null;
    }

    private static Expression<Func<AlgorithmProvider, bool>> BuildKeywordPredicate(SearchPagedDto input)
    {
        if (input.Keywords.IsNullOrWhiteSpace())
        {
            return x => true;
        }

        var keywords = input.Keywords!;
        return x => x.Code.Contains(keywords) || x.Name.Contains(keywords);
    }
}
