using System.Net;
using NXAI.Manufacturing.Application.Contracts.Dtos;
using NXAI.Manufacturing.Application.Contracts.Interfaces;
using NXAI.Manufacturing.Application.Coordination;
using NXAI.Manufacturing.Application.Mappers;
using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Exceptions;
using NXAI.Manufacturing.Domain.Ports;
using NXAI.Manufacturing.Domain.Queries;
using NXAI.Manufacturing.Domain.Repositories;

namespace NXAI.Manufacturing.Application.Services;

/// <summary>
/// 生产退料单应用服务：创建/过账/查询编排。
/// <para>过账接口在 Contracts 标注 <see cref="UnitOfWorkAttribute"/>，与供应链库存同一模块事务提交。</para>
/// </summary>
/// <param name="materialReturnRepository">退料聚合仓储。</param>
/// <param name="materialReturnQuery">退料分页查询。</param>
/// <param name="numberAllocator">退料单号分配器。</param>
/// <param name="returnCoordinator">退料跨域协调（SN 解析、库存 Port）。</param>
/// <param name="referenceCoordinator">主数据/仓库校验。</param>
public sealed class MaterialReturnService(
    IMaterialReturnRepository materialReturnRepository,
    IMaterialReturnQuery materialReturnQuery,
    IMaterialReturnNumberAllocator numberAllocator,
    ManufacturingReturnCoordinator returnCoordinator,
    ManufacturingReferenceCoordinator referenceCoordinator) : AbstractAppService, IMaterialReturnService
{
    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateAsync(MaterialReturnCreationDto input)
    {
        input.TrimStringFields();
        try
        {
            var command = MaterialReturnCommandMapper.ToCommand(input);
            await referenceCoordinator.ValidateWarehouseForMaterialReturnAsync(command.WarehouseId);

            var materialIds = command.Lines.Select(x => x.MaterialId).Distinct().ToList();
            command.MaterialLabels = materialIds.Count == 0
                ? new Dictionary<long, Domain.Models.MaterialRef>()
                : await referenceCoordinator.GetMaterialLabelsAsync(materialIds);

            var serialIds = await returnCoordinator.ResolveMaterialSerialIdsAsync(command);
            var returnDate = command.ReturnDate ?? DateTime.Now;
            var returnNo = await numberAllocator.AllocateAsync(returnDate);
            var entity = MaterialReturn.Create(command, returnNo.Value, serialIds);
            await materialReturnRepository.InsertAsync(entity);

            return new IdDto(entity.Id);
        }
        catch (MaterialReturnDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult> PostAsync(long materialReturnId)
    {
        try
        {
            var materialReturn = await materialReturnRepository.GetForWriteWithLinesAsync(materialReturnId)
                ?? throw new MaterialReturnNotFoundException();

            var serials = await materialReturnRepository.GetSerialsByReturnIdAsync(materialReturnId);
            var plan = materialReturn.Post(serials.ToList());
            await returnCoordinator.PostReturnInventoryAsync(plan);
            await materialReturnRepository.UpdateAsync(materialReturn);

            return ServiceResult();
        }
        catch (MaterialReturnNotFoundException ex)
        {
            return Problem(HttpStatusCode.NotFound, ex.Message);
        }
        catch (MaterialReturnDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<PageModelDto<MaterialReturnDto>> GetPagedAsync(MaterialReturnSearchDto input)
    {
        input.TrimStringFields();
        var result = await materialReturnQuery.SearchAsync(new MaterialReturnSearchCriteria
        {
            Status = input.Status,
            WorkOrderId = input.WorkOrderId,
            Keywords = input.Keywords,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<MaterialReturnDto>(input);
        }

        return new PageModelDto<MaterialReturnDto>(input, result.Items.Select(Map).ToList(), result.Total);
    }

    /// <inheritdoc />
    public async Task<MaterialReturnDto?> GetAsync(long materialReturnId)
    {
        var entity = await materialReturnRepository.GetWithLinesAsync(materialReturnId);
        return entity is null ? null : Map(entity);
    }

    /// <summary>
    /// 聚合根 → API 详情 DTO（不含序列号明细，仅行级数量）。
    /// </summary>
    /// <param name="entity">退料聚合。</param>
    private static MaterialReturnDto Map(MaterialReturn entity) => new()
    {
        Id = entity.Id,
        ReturnNo = entity.ReturnNo,
        WorkOrderId = entity.WorkOrderId,
        WorkOrderIssueId = entity.WorkOrderIssueId,
        WarehouseId = entity.WarehouseId,
        Status = entity.Status,
        ReturnDate = entity.ReturnDate,
        PostedTime = entity.PostedTime,
        Remark = entity.Remark,
        Lines = entity.Lines.Where(x => !x.IsDeleted).OrderBy(x => x.LineNo).Select(x => new MaterialReturnLineDto
        {
            Id = x.Id,
            LineNo = x.LineNo,
            MaterialId = x.MaterialId,
            Qty = x.Qty,
            Remark = x.Remark,
        }).ToList(),
    };
}
