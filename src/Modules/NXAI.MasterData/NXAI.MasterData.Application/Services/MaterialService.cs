namespace NXAI.MasterData.Application.Services;

public sealed class MaterialService(IEfRepository<Material> repo) : AbstractAppService, IMaterialService
{
    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateAsync(MaterialCreationDto input)
    {
        input.TrimStringFields();
        var codeProblem = await ValidateCodeUniqueAsync(input, null);
        if (codeProblem is not null)
        {
            return codeProblem;
        }

        var entity = Mapper.Map<Material>(input, IdGenerater.GetNextId());
        await repo.InsertAsync(entity);
        return new IdDto(entity.Id);
    }

    /// <inheritdoc />
    public async Task<ServiceResult> UpdateAsync(long id, MaterialUpdationDto input)
    {
        var entity = await repo.FetchAsync(x => x.Id == id, noTracking: false);
        if (entity is null)
        {
            return Problem(HttpStatusCode.NotFound, "Record does not exist");
        }

        input.TrimStringFields();
        var codeProblem = await ValidateCodeUniqueAsync(input, id);
        if (codeProblem is not null)
        {
            return codeProblem;
        }

        var newEntity = Mapper.Map(input, entity);
        await repo.UpdateAsync(newEntity);
        return ServiceResult();
    }

    /// <inheritdoc />
    public async Task<ServiceResult> DeleteAsync(long[] ids)
    {
        await repo.ExecuteDeleteAsync(x => ids.Contains(x.Id));
        return ServiceResult();
    }

    /// <inheritdoc />
    public async Task<MaterialDto?> GetAsync(long id)
    {
        var entity = await repo.FetchAsync(x => x.Id == id);
        return entity is null ? default : Mapper.Map<MaterialDto>(entity);
    }

    /// <inheritdoc />
    public async Task<PageModelDto<MaterialDto>> GetPagedAsync(SearchPagedDto input)
    {
        input.TrimStringFields();
        var whereExpr = BuildKeywordPredicate(input);

        var total = await repo.CountAsync(whereExpr);
        if (total == 0)
        {
            return new PageModelDto<MaterialDto>(input);
        }

        var entities = await repo
            .Where(whereExpr)
            .OrderByDescending(x => x.Id)
            .Skip(input.SkipRows())
            .Take(input.PageSize)
            .ToListAsync();

        var dtos = Mapper.Map<List<MaterialDto>>(entities);
        return new PageModelDto<MaterialDto>(input, dtos, total);
    }

    private Expression<Func<Material, bool>> BuildKeywordPredicate(SearchPagedDto input)
    {
        if (input.Keywords.IsNullOrWhiteSpace())
        {
            return x => true;
        }

        var keywords = input.Keywords!;
        return ExpressionCreator
            .New<Material>()
            .And(x => EF.Functions.Like(x.Code, $"%{keywords}%")
                      || EF.Functions.Like(x.Name, $"%{keywords}%"));
    }

    private async Task<ProblemDetails?> ValidateCodeUniqueAsync(MaterialCreationDto input, long? excludeId)
    {
        if (input.Code.IsNullOrWhiteSpace())
        {
            return null;
        }

        var exists = excludeId.HasValue
            ? await repo.AnyAsync(x => x.Code == input.Code && x.Id != excludeId)
            : await repo.AnyAsync(x => x.Code == input.Code);

        return exists ? Problem(HttpStatusCode.BadRequest, "This code already exists") : null;
    }
}
