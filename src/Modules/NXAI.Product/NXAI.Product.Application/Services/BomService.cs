namespace NXAI.Product.Application.Services;

using NXAI.Product.Application.Contracts.Enums;
using NXAI.Product.Domain.Queries;
using NXAI.Product.Domain.Repositories;
public sealed class BomService(
    IBomRepository repo,
    IBomQuery query,
    IBomDtoEnricher enricher) : AbstractAppService, IBomService
{
    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateManufacturingAsync(BomCreationDto input)
    {
        input.BomType = (int)BomType.Manufacturing;
        if (!input.OutputProductId.HasValue || input.OutputProductId.Value <= 0)
        {
            return Problem(HttpStatusCode.BadRequest, "请选择生产成品");
        }

        return await CreateAsync(input);
    }

    /// <inheritdoc />
    public Task<ServiceResult<IdDto>> CreateSalesKitAsync(BomCreationDto input)
    {
        input.BomType = (int)BomType.SalesKit;
        return CreateAsync(input);
    }

    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateAsync(BomCreationDto input)
    {
        input.TrimStringFields();
        var codeProblem = await ValidateCodeUniqueAsync(input.Code, null);
        if (codeProblem is not null)
        {
            return codeProblem;
        }

        var entity = Mapper.Map<Bom>(input, IdGenerater.GetNextId());
        await repo.InsertAsync(entity);
        return new IdDto(entity.Id);
    }

    /// <inheritdoc />
    public async Task<ServiceResult> UpdateAsync(long id, BomUpdationDto input)
    {
        var entity = await repo.GetForWriteAsync(id);
        if (entity is null)
        {
            return Problem(HttpStatusCode.NotFound, "BOM 不存在");
        }

        if (entity.BomType != input.BomType)
        {
            return Problem(HttpStatusCode.BadRequest, "不可变更 BOM 业务类型");
        }

        if (entity.BomType == (int)BomType.Manufacturing
            && (!input.OutputProductId.HasValue || input.OutputProductId.Value <= 0))
        {
            return Problem(HttpStatusCode.BadRequest, "请选择生产成品");
        }

        input.TrimStringFields();
        var codeProblem = await ValidateCodeUniqueAsync(input.Code, id);
        if (codeProblem is not null)
        {
            return codeProblem;
        }

        Mapper.Map(input, entity);
        await repo.UpdateAsync(entity);
        return ServiceResult();
    }

    /// <inheritdoc />
    public async Task<ServiceResult> DeleteAsync(long[] ids)
    {
        await repo.DeleteAsync(ids);
        return ServiceResult();
    }

    /// <inheritdoc />
    public async Task<BomDto?> GetAsync(long id)
    {
        var entity = await repo.GetAsync(id);
        if (entity is null)
        {
            return default;
        }

        var dto = Mapper.Map<BomDto>(entity);
        await enricher.EnrichBomsAsync([dto]);
        return dto;
    }

    /// <inheritdoc />
    public async Task<PageModelDto<BomDto>> GetPagedAsync(SearchPagedDto input)
    {
        input.TrimStringFields();
        var result = await query.SearchAsync(new BomSearchCriteria
        {
            Keywords = input.Keywords,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<BomDto>(input);
        }

        var dtos = Mapper.Map<List<BomDto>>(result.Items);
        await enricher.EnrichBomsAsync(dtos);
        return new PageModelDto<BomDto>(input, dtos, result.Total);
    }

    /// <inheritdoc />
    public Task<PageModelDto<BomDto>> GetManufacturingPagedAsync(SearchPagedDto input)
        => GetPagedByTypeAsync(input, (int)BomType.Manufacturing);

    /// <inheritdoc />
    public Task<PageModelDto<BomDto>> GetSalesKitPagedAsync(SearchPagedDto input)
        => GetPagedByTypeAsync(input, (int)BomType.SalesKit);

    private async Task<PageModelDto<BomDto>> GetPagedByTypeAsync(SearchPagedDto input, int bomType)
    {
        input.TrimStringFields();
        var result = await query.SearchAsync(new BomSearchCriteria
        {
            BomType = bomType,
            Keywords = input.Keywords,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<BomDto>(input);
        }

        var dtos = Mapper.Map<List<BomDto>>(result.Items);
        await enricher.EnrichBomsAsync(dtos);
        return new PageModelDto<BomDto>(input, dtos, result.Total);
    }

    private async Task<ProblemDetails?> ValidateCodeUniqueAsync(string code, long? excludeId)
    {
        if (code.IsNullOrWhiteSpace())
        {
            return null;
        }

        var exists = await repo.ExistsByCodeAsync(code, excludeId);
        return exists ? Problem(HttpStatusCode.BadRequest, "BOM 编码已存在") : null;
    }
}
