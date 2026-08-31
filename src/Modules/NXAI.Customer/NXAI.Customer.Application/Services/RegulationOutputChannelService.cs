using NXAI.Customer.Application.Contracts.Enums;
using NXAI.Customer.Domain.Queries;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Application.Services;

public sealed class RegulationOutputChannelService(
    IRegulationOutputChannelRepository repo,
    IRegulationOutputChannelQuery query) : AbstractAppService, IRegulationOutputChannelService
{
    private static readonly HashSet<int> AllowedItemTypes =
    [
        (int)RegulationTemplateItemType.Product,
        (int)RegulationTemplateItemType.FoodTherapy,
        (int)RegulationTemplateItemType.PhysicalTherapy,
        (int)RegulationTemplateItemType.ChineseMedicine,
        (int)RegulationTemplateItemType.Acupuncture,
        (int)RegulationTemplateItemType.Massage,
    ];

    public async Task<ServiceResult<IdDto>> CreateAsync(RegulationOutputChannelCreationDto input)
    {
        input.TrimStringFields();
        var problem = await ValidateAsync(input, null);
        if (problem is not null)
        {
            return problem;
        }

        var entity = Mapper.Map<RegulationOutputChannel>(input, IdGenerater.GetNextId());
        entity.ItemType = (int)input.ItemType;
        entity.CustomerId = input.CustomerId;
        await repo.InsertAsync(entity);
        return new IdDto(entity.Id);
    }

    public async Task<ServiceResult> UpdateAsync(long id, RegulationOutputChannelUpdationDto input)
    {
        var entity = await repo.GetForWriteAsync(id);
        if (entity is null)
        {
            return Problem(HttpStatusCode.NotFound, "Record does not exist");
        }

        input.TrimStringFields();
        input.Code = entity.Code;
        input.ItemType = (RegulationTemplateItemType)entity.ItemType;
        input.CustomerId = entity.CustomerId;

        var problem = await ValidateAsync(input, id);
        if (problem is not null)
        {
            return problem;
        }

        entity.Name = input.Name;
        entity.SortNo = input.SortNo;
        entity.Status = input.Status;
        entity.Remark = input.Remark ?? string.Empty;
        await repo.UpdateAsync(entity);
        return ServiceResult();
    }

    public async Task<ServiceResult> DeleteAsync(long[] ids)
    {
        await repo.DeleteAsync(ids);
        return ServiceResult();
    }

    public async Task<RegulationOutputChannelDto?> GetAsync(long id)
    {
        var entity = await repo.GetAsync(id);
        return entity is null ? default : Mapper.Map<RegulationOutputChannelDto>(entity);
    }

    public async Task<PageModelDto<RegulationOutputChannelDto>> GetPagedAsync(RegulationOutputChannelSearchDto input)
    {
        input.TrimStringFields();
        var result = await query.SearchAsync(new RegulationOutputChannelSearchCriteria
        {
            Keywords = input.Keywords,
            CustomerId = input.CustomerId,
            PlatformDefaultOnly = input.PlatformDefaultOnly,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<RegulationOutputChannelDto>(input);
        }

        var dtos = Mapper.Map<List<RegulationOutputChannelDto>>(result.Items);
        return new PageModelDto<RegulationOutputChannelDto>(input, dtos, result.Total);
    }

    public async Task<List<RegulationOutputChannelDto>> GetResolvedForCustomerAsync(long? customerId)
    {
        var items = await repo.ListEnabledForCustomerAsync(customerId);
        return Mapper.Map<List<RegulationOutputChannelDto>>(items);
    }

    private async Task<ProblemDetails?> ValidateAsync(RegulationOutputChannelCreationDto input, long? excludeId)
    {
        if (input.Code.IsNullOrWhiteSpace() || input.Name.IsNullOrWhiteSpace())
        {
            return Problem(HttpStatusCode.BadRequest, "Code and name are required");
        }

        if (!AllowedItemTypes.Contains((int)input.ItemType))
        {
            return Problem(HttpStatusCode.BadRequest, "Unsupported output item type");
        }

        if (await repo.ExistsByCodeAsync(input.Code, input.CustomerId, excludeId))
        {
            return Problem(HttpStatusCode.BadRequest, "This code already exists");
        }

        if (await repo.ExistsByItemTypeAsync((int)input.ItemType, input.CustomerId, excludeId))
        {
            return Problem(HttpStatusCode.BadRequest, "This item type is already configured");
        }

        return null;
    }
}
