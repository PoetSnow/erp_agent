using NXAI.Customer.Domain.Queries;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Application.Services;

public sealed class DiagnosisMatchDimensionItemService(
    IDiagnosisMatchDimensionItemRepository repo,
    IDiagnosisMatchDimensionItemQuery query) : AbstractAppService, IDiagnosisMatchDimensionItemService
{
    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateAsync(DiagnosisMatchDimensionItemCreationDto input)
    {
        input.TrimStringFields();
        var codeProblem = await ValidateCodeUniqueAsync(input, null);
        if (codeProblem is not null)
        {
            return codeProblem;
        }

        var entity = Mapper.Map<DiagnosisMatchDimensionItem>(input, IdGenerater.GetNextId());
        await repo.InsertAsync(entity);
        return new IdDto(entity.Id);
    }

    /// <inheritdoc />
    public async Task<ServiceResult> UpdateAsync(long id, DiagnosisMatchDimensionItemUpdationDto input)
    {
        var entity = await repo.GetForWriteAsync(id);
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
    public async Task<DiagnosisMatchDimensionItemDto?> GetAsync(long id)
    {
        var entity = await repo.GetAsync(id);
        return entity is null ? default : Mapper.Map<DiagnosisMatchDimensionItemDto>(entity);
    }

    /// <inheritdoc />
    public async Task<PageModelDto<DiagnosisMatchDimensionItemDto>> GetPagedAsync(DiagnosisMatchDimensionItemSearchDto input)
    {
        input.TrimStringFields();
        var result = await query.SearchAsync(new DiagnosisMatchDimensionItemSearchCriteria
        {
            Keywords = input.Keywords,
            MatchDimensionId = input.MatchDimensionId,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<DiagnosisMatchDimensionItemDto>(input);
        }

        var dtos = Mapper.Map<List<DiagnosisMatchDimensionItemDto>>(result.Items);
        return new PageModelDto<DiagnosisMatchDimensionItemDto>(input, dtos, result.Total);
    }

    private async Task<ProblemDetails?> ValidateCodeUniqueAsync(DiagnosisMatchDimensionItemCreationDto input, long? excludeId)
    {
        if (input.Code.IsNullOrWhiteSpace())
        {
            return null;
        }

        var exists = await repo.ExistsByCodeAsync(input.Code, excludeId);
        return exists ? Problem(HttpStatusCode.BadRequest, "This code already exists") : null;
    }
}
