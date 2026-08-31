using NXAI.Product.Application.Contracts.Enums;
using NXAI.Product.Domain.Queries;
using NXAI.Product.Domain.Repositories;
namespace NXAI.Product.Application.Services;

public sealed class BomLineService(
    IBomLineRepository lineRepo,
    IBomRepository bomRepo,
    IBomLineQuery query,
    IBomDtoEnricher enricher) : AbstractAppService, IBomLineService
{
    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateAsync(BomLineCreationDto input)
    {
        input.TrimStringFields();
        var validation = ValidateLine(input.LineType, input.MaterialId, input.ProductId);
        if (validation is not null)
        {
            return validation;
        }

        var bomValidation = await ValidateAgainstBomTypeAsync(input.BomId, input.LineType);
        if (bomValidation is not null)
        {
            return bomValidation;
        }

        var entity = Mapper.Map<BomLine>(input, IdGenerater.GetNextId());
        await lineRepo.InsertAsync(entity);
        return new IdDto(entity.Id);
    }

    /// <inheritdoc />
    public async Task<ServiceResult> UpdateAsync(long id, BomLineUpdationDto input)
    {
        var entity = await lineRepo.GetForWriteAsync(id);
        if (entity is null)
        {
            return Problem(HttpStatusCode.NotFound, "BOM 明细不存在");
        }

        input.TrimStringFields();
        var validation = ValidateLine(input.LineType, input.MaterialId, input.ProductId);
        if (validation is not null)
        {
            return validation;
        }

        var bomValidation = await ValidateAgainstBomTypeAsync(input.BomId, input.LineType);
        if (bomValidation is not null)
        {
            return bomValidation;
        }

        Mapper.Map(input, entity);
        await lineRepo.UpdateAsync(entity);
        return ServiceResult();
    }

    /// <inheritdoc />
    public async Task<ServiceResult> DeleteAsync(long[] ids)
    {
        await lineRepo.DeleteAsync(ids);
        return ServiceResult();
    }

    /// <inheritdoc />
    public async Task<BomLineDto?> GetAsync(long id)
    {
        var entity = await lineRepo.GetAsync(id);
        if (entity is null)
        {
            return default;
        }

        var dto = Mapper.Map<BomLineDto>(entity);
        await enricher.EnrichLinesAsync([dto]);
        return dto;
    }

    /// <inheritdoc />
    public async Task<PageModelDto<BomLineDto>> GetPagedAsync(SearchPagedDto input)
    {
        input.TrimStringFields();
        var result = await query.SearchAsync(new BomLineSearchCriteria
        {
            Keywords = input.Keywords,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<BomLineDto>(input);
        }

        var dtos = Mapper.Map<List<BomLineDto>>(result.Items);
        await enricher.EnrichLinesAsync(dtos);
        return new PageModelDto<BomLineDto>(input, dtos, result.Total);
    }

    /// <summary>
    /// 生产 BOM 仅允许物料子件；销售套装 BOM 仅允许成品子件（成品组合销售，不涉及生产）。
    /// </summary>
    private async Task<ServiceResult?> ValidateAgainstBomTypeAsync(long bomId, int lineType)
    {
        var bom = await bomRepo.GetAsync(bomId);
        if (bom is null)
        {
            return Problem(HttpStatusCode.NotFound, "BOM 不存在");
        }

        if (bom.BomType == (int)BomType.Manufacturing && lineType != (int)BomLineType.Material)
        {
            return Problem(HttpStatusCode.BadRequest, "生产 BOM 明细仅允许物料子件");
        }

        if (bom.BomType == (int)BomType.SalesKit && lineType != (int)BomLineType.Product)
        {
            return Problem(HttpStatusCode.BadRequest, "销售套装明细仅允许成品，不能选物料");
        }

        return null;
    }

    private static ServiceResult? ValidateLine(int lineType, long? materialId, long? productId)
    {
        if (lineType == (int)BomLineType.Material)
        {
            if (materialId is null or <= 0)
            {
                return Problem(HttpStatusCode.BadRequest, "物料行须指定 MaterialId");
            }

            if (productId is > 0)
            {
                return Problem(HttpStatusCode.BadRequest, "物料行不可指定 ProductId");
            }
        }
        else if (lineType == (int)BomLineType.Product)
        {
            if (productId is null or <= 0)
            {
                return Problem(HttpStatusCode.BadRequest, "产品行须指定 ProductId");
            }

            if (materialId is > 0)
            {
                return Problem(HttpStatusCode.BadRequest, "产品行不可指定 MaterialId");
            }
        }
        else
        {
            return Problem(HttpStatusCode.BadRequest, "明细行类型无效");
        }

        return null;
    }
}
