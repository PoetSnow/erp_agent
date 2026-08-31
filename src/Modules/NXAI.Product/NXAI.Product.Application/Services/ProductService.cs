namespace NXAI.Product.Application.Services;

using NXAI.Product.Domain.Queries;
using NXAI.Product.Domain.Repositories;
public sealed class ProductService(
    IProductRepository repo,
    IProductQuery query,
    IProductDtoEnricher enricher) : AbstractAppService, IProductService
{
    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateAsync(ProductCreationDto input)
    {
        input.TrimStringFields();
        var codeProblem = await ValidateCodeUniqueAsync(input.Code, null);
        if (codeProblem is not null)
        {
            return codeProblem;
        }

        var entity = Mapper.Map<ProductEntity>(input, IdGenerater.GetNextId());
        await repo.InsertAsync(entity);
        return new IdDto(entity.Id);
    }

    /// <inheritdoc />
    public async Task<ServiceResult> UpdateAsync(long id, ProductUpdationDto input)
    {
        var entity = await repo.GetForWriteAsync(id);
        if (entity is null)
        {
            return Problem(HttpStatusCode.NotFound, "产品不存在");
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
    public async Task<ProductDto?> GetAsync(long id)
    {
        var entity = await repo.GetAsync(id);
        if (entity is null)
        {
            return default;
        }

        var dto = Mapper.Map<ProductDto>(entity);
        await enricher.EnrichAsync([dto]);
        return dto;
    }

    /// <inheritdoc />
    public async Task<PageModelDto<ProductDto>> GetPagedAsync(SearchPagedDto input)
    {
        input.TrimStringFields();
        var result = await query.SearchAsync(new ProductSearchCriteria
        {
            Keywords = input.Keywords,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<ProductDto>(input);
        }

        var dtos = Mapper.Map<List<ProductDto>>(result.Items);
        await enricher.EnrichAsync(dtos);
        return new PageModelDto<ProductDto>(input, dtos, result.Total);
    }

    private async Task<ProblemDetails?> ValidateCodeUniqueAsync(string code, long? excludeId)
    {
        if (code.IsNullOrWhiteSpace())
        {
            return null;
        }

        var exists = await repo.ExistsByCodeAsync(code, excludeId);
        return exists ? Problem(HttpStatusCode.BadRequest, "产品编码已存在") : null;
    }
}
