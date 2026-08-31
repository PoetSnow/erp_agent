using NXAI.Customer.Application.Contracts.Enums;
using NXAI.Customer.Domain.Queries;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Application.Services;

public sealed class CustomerService(
    ICustomerRepository repo,
    ICustomerQuery query) : AbstractAppService, ICustomerService
{
    public async Task<ServiceResult<IdDto>> CreateAsync(CustomerCreationDto input)
    {
        input.TrimStringFields();
        var codeProblem = await ValidateCodeUniqueAsync(input.Code, null);
        if (codeProblem is not null)
        {
            return codeProblem;
        }

        if (input.ParentCustomerId.HasValue && !await repo.ExistsAsync(input.ParentCustomerId.Value))
        {
            return Problem(HttpStatusCode.BadRequest, "上级客户不存在");
        }

        var entity = Mapper.Map<CustomerProfile>(input, IdGenerater.GetNextId());
        await repo.InsertAsync(entity);
        return new IdDto(entity.Id);
    }

    public async Task<ServiceResult> UpdateAsync(long id, CustomerUpdationDto input)
    {
        var entity = await repo.GetForWriteAsync(id);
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

        if (input.ParentCustomerId == id)
        {
            return Problem(HttpStatusCode.BadRequest, "上级客户不能是自己");
        }

        if (input.ParentCustomerId.HasValue && !await repo.ExistsAsync(input.ParentCustomerId.Value))
        {
            return Problem(HttpStatusCode.BadRequest, "上级客户不存在");
        }

        Mapper.Map(input, entity);
        await repo.UpdateAsync(entity);
        return ServiceResult();
    }

    public async Task<ServiceResult> DeleteAsync(long[] ids)
    {
        await repo.DeleteAsync(ids);
        return ServiceResult();
    }

    public async Task<CustomerDto?> GetAsync(long id)
    {
        var entity = await repo.GetAsync(id);
        return entity is null ? default : Mapper.Map<CustomerDto>(entity);
    }

    public async Task<PageModelDto<CustomerDto>> GetPagedAsync(SearchPagedDto input)
    {
        input.TrimStringFields();
        var result = await query.SearchAsync(new CustomerSearchCriteria
        {
            Keywords = input.Keywords,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<CustomerDto>(input);
        }

        var dtos = Mapper.Map<List<CustomerDto>>(result.Items);
        return new PageModelDto<CustomerDto>(input, dtos, result.Total);
    }

    public async Task<IReadOnlyList<CustomerOptionDto>> GetOptionsAsync(string? keywords = null)
    {
        var items = await query.ListOptionsAsync(keywords, take: 200);
        return Mapper.Map<List<CustomerOptionDto>>(items);
    }

    private async Task<ProblemDetails?> ValidateCodeUniqueAsync(string code, long? excludeId)
    {
        if (code.IsNullOrWhiteSpace())
        {
            return null;
        }

        var exists = await repo.ExistsByCodeAsync(code, excludeId);
        return exists ? Problem(HttpStatusCode.BadRequest, "This code already exists") : null;
    }
}
