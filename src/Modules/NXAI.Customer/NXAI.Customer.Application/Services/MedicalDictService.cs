using NXAI.Customer.Domain.Queries;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Application.Services;

public sealed class MedicalDictService(
    IMedicalDictRepository repo,
    IMedicalDictQuery query) : AbstractAppService, IMedicalDictService
{
    private static readonly HashSet<string> ValidModalities = new(StringComparer.OrdinalIgnoreCase)
    {
        "tongue", "face", "pulse",
    };

    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateAsync(MedicalDictCreationDto input)
    {
        input.TrimStringFields();
        var modalityProblem = ValidateModality(input);
        if (modalityProblem is not null)
        {
            return modalityProblem;
        }

        var codeProblem = await ValidateCodeUniqueAsync(input, null);
        if (codeProblem is not null)
        {
            return codeProblem;
        }

        var entity = Mapper.Map<MedicalDict>(input, IdGenerater.GetNextId());
        await repo.InsertAsync(entity);
        return new IdDto(entity.Id);
    }

    /// <inheritdoc />
    public async Task<ServiceResult> UpdateAsync(long id, MedicalDictUpdationDto input)
    {
        var entity = await repo.GetForWriteAsync(id);
        if (entity is null)
        {
            return Problem(HttpStatusCode.NotFound, "Record does not exist");
        }

        input.TrimStringFields();
        var modalityProblem = ValidateModality(input);
        if (modalityProblem is not null)
        {
            return modalityProblem;
        }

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
    public async Task<MedicalDictDto?> GetAsync(long id)
    {
        var entity = await repo.GetAsync(id);
        return entity is null ? default : Mapper.Map<MedicalDictDto>(entity);
    }

    /// <inheritdoc />
    public async Task<PageModelDto<MedicalDictDto>> GetPagedAsync(MedicalDictSearchDto input)
    {
        input.TrimStringFields();
        var result = await query.SearchAsync(new MedicalDictSearchCriteria
        {
            Keywords = input.Keywords,
            Modality = input.Modality,
            Status = input.Status,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<MedicalDictDto>(input);
        }

        var dtos = Mapper.Map<List<MedicalDictDto>>(result.Items);
        return new PageModelDto<MedicalDictDto>(input, dtos, result.Total);
    }

    private ProblemDetails? ValidateModality(MedicalDictCreationDto input)
    {
        if (input.Modality.IsNullOrWhiteSpace() || !ValidModalities.Contains(input.Modality.Trim()))
        {
            return Problem(HttpStatusCode.BadRequest, "Modality must be tongue, face, or pulse");
        }

        return null;
    }

    private async Task<ProblemDetails?> ValidateCodeUniqueAsync(MedicalDictCreationDto input, long? excludeId)
    {
        if (input.Code.IsNullOrWhiteSpace())
        {
            return null;
        }

        var exists = await repo.ExistsByCodeAsync(input.Code, excludeId);
        return exists ? Problem(HttpStatusCode.BadRequest, "This code already exists") : null;
    }
}
