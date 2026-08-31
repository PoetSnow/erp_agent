using NXAI.Customer.Domain.Queries;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Application.Services;

public sealed class MedicalDictItemService(
    IMedicalDictItemRepository repo,
    IMedicalDictItemQuery query) : AbstractAppService, IMedicalDictItemService
{
    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateAsync(MedicalDictItemCreationDto input)
    {
        input.TrimStringFields();
        var uniqueProblem = await ValidateDictValueUniqueAsync(input, null);
        if (uniqueProblem is not null)
        {
            return uniqueProblem;
        }

        var entity = Mapper.Map<MedicalDictItem>(input, IdGenerater.GetNextId());
        await repo.InsertAsync(entity);
        return new IdDto(entity.Id);
    }

    /// <inheritdoc />
    public async Task<ServiceResult> UpdateAsync(long id, MedicalDictItemUpdationDto input)
    {
        var entity = await repo.GetForWriteAsync(id);
        if (entity is null)
        {
            return Problem(HttpStatusCode.NotFound, "Record does not exist");
        }

        input.TrimStringFields();
        var uniqueProblem = await ValidateDictValueUniqueAsync(input, id);
        if (uniqueProblem is not null)
        {
            return uniqueProblem;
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
    public async Task<MedicalDictItemDto?> GetAsync(long id)
    {
        var entity = await repo.GetAsync(id);
        return entity is null ? default : Mapper.Map<MedicalDictItemDto>(entity);
    }

    /// <inheritdoc />
    public async Task<PageModelDto<MedicalDictItemDto>> GetPagedAsync(MedicalDictItemSearchDto input)
    {
        input.TrimStringFields();
        var result = await query.SearchAsync(new MedicalDictItemSearchCriteria
        {
            Keywords = input.Keywords,
            DictCode = input.DictCode,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<MedicalDictItemDto>(input);
        }

        var dtos = Mapper.Map<List<MedicalDictItemDto>>(result.Items);
        return new PageModelDto<MedicalDictItemDto>(input, dtos, result.Total);
    }

    private async Task<ProblemDetails?> ValidateDictValueUniqueAsync(MedicalDictItemCreationDto input, long? excludeId)
    {
        if (input.DictCode.IsNullOrWhiteSpace() || input.Value.IsNullOrWhiteSpace())
        {
            return null;
        }

        var exists = await repo.ExistsByDictValueAsync(input.DictCode, input.Value, excludeId);
        return exists ? Problem(HttpStatusCode.BadRequest, "This dictionary value already exists") : null;
    }
}
