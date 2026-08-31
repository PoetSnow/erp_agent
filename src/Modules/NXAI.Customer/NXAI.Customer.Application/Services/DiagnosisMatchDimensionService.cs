using NXAI.Customer.Application.Contracts.Interfaces;
using NXAI.Customer.Domain.Queries;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Application.Services;

public sealed class DiagnosisMatchDimensionService(
    IDiagnosisMatchDimensionRepository repo,
    IDiagnosisMatchDimensionQuery query,
    IMedicalDictRepository medicalDictRepo) : AbstractAppService, IDiagnosisMatchDimensionService
{
    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateAsync(DiagnosisMatchDimensionCreationDto input)
    {
        input.TrimStringFields();
        var prepareProblem = await PrepareAndValidateAsync(input, null);
        if (prepareProblem is not null)
        {
            return prepareProblem;
        }

        var entity = Mapper.Map<DiagnosisMatchDimension>(input, IdGenerater.GetNextId());
        await repo.InsertAsync(entity);
        return new IdDto(entity.Id);
    }

    /// <inheritdoc />
    public async Task<ServiceResult> UpdateAsync(long id, DiagnosisMatchDimensionUpdationDto input)
    {
        var entity = await repo.GetForWriteAsync(id);
        if (entity is null)
        {
            return Problem(HttpStatusCode.NotFound, "Record does not exist");
        }

        input.TrimStringFields();
        input.Code = entity.Code;
        input.DictCode = entity.DictCode;
        input.Modality = entity.Modality;
        input.ReportFieldKey = entity.ReportFieldKey;
        input.Cardinality = entity.Cardinality;
        input.ValueSource = entity.ValueSource;
        input.SortNo = entity.SortNo;
        input.ParentDimensionId = entity.ParentDimensionId;

        var prepareProblem = await PrepareAndValidateAsync(input, id);
        if (prepareProblem is not null)
        {
            return prepareProblem;
        }

        entity.Name = input.Name;
        entity.Status = input.Status;
        entity.Remark = input.Remark ?? string.Empty;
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
    public async Task<DiagnosisMatchDimensionDto?> GetAsync(long id)
    {
        var entity = await repo.GetAsync(id);
        return entity is null ? default : Mapper.Map<DiagnosisMatchDimensionDto>(entity);
    }

    /// <inheritdoc />
    public async Task<PageModelDto<DiagnosisMatchDimensionDto>> GetPagedAsync(SearchPagedDto input)
    {
        input.TrimStringFields();
        var result = await query.SearchAsync(new DiagnosisMatchDimensionSearchCriteria
        {
            Keywords = input.Keywords,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<DiagnosisMatchDimensionDto>(input);
        }

        var dtos = Mapper.Map<List<DiagnosisMatchDimensionDto>>(result.Items);
        return new PageModelDto<DiagnosisMatchDimensionDto>(input, dtos, result.Total);
    }

    private async Task<ProblemDetails?> PrepareAndValidateAsync(DiagnosisMatchDimensionCreationDto input, long? excludeId)
    {
        if (input.Modality.IsNullOrWhiteSpace() || input.DictCode.IsNullOrWhiteSpace())
        {
            return Problem(HttpStatusCode.BadRequest, "Modality and medical dictionary are required");
        }

        var dict = await medicalDictRepo.GetByCodeAsync(input.DictCode);
        if (dict is null || !dict.Status)
        {
            return Problem(HttpStatusCode.BadRequest, "Medical dictionary does not exist or is disabled");
        }

        if (!DiagnosisDimensionFieldResolver.MatchesModality(dict, input.Modality))
        {
            return Problem(HttpStatusCode.BadRequest, "This medical dictionary is not applicable to the selected modality");
        }

        if (await repo.ExistsByModalityAndDictCodeAsync(input.Modality, input.DictCode, excludeId))
        {
            return Problem(HttpStatusCode.BadRequest, "This modality and dictionary combination already exists");
        }

        DiagnosisDimensionFieldResolver.ApplyFromMedicalDict(input, dict);

        if (input.Name.IsNullOrWhiteSpace())
        {
            input.Name = dict.Name;
        }

        return await ValidateCodeUniqueAsync(input, excludeId);
    }

    private async Task<ProblemDetails?> ValidateCodeUniqueAsync(DiagnosisMatchDimensionCreationDto input, long? excludeId)
    {
        if (input.Code.IsNullOrWhiteSpace())
        {
            return null;
        }

        var exists = await repo.ExistsByCodeAsync(input.Code, excludeId);
        return exists ? Problem(HttpStatusCode.BadRequest, "This code already exists") : null;
    }
}
