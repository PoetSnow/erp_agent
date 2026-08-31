using NXAI.SupplyChain.Application.Coordination;
using NXAI.SupplyChain.Application.Contracts.Dtos.PurchaseReturn;
using NXAI.SupplyChain.Application.Contracts.Interfaces;
using NXAI.SupplyChain.Application.Mappers;
using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Exceptions;
using NXAI.SupplyChain.Domain.Ports;
using NXAI.SupplyChain.Domain.Queries;
using NXAI.SupplyChain.Domain.Repositories;

namespace NXAI.SupplyChain.Application.Services;

public sealed class PurchaseReturnService(
    IPurchaseReturnRepository purchaseReturnRepository,
    IPurchaseReturnQuery purchaseReturnQuery,
    IPurchaseOrderRepository purchaseOrderRepository,
    IPurchaseReturnNumberAllocator numberAllocator,
    InventoryReferenceCoordinator inventoryCoordinator,
    SupplyChainReferenceCoordinator referenceCoordinator) : AbstractAppService, IPurchaseReturnService
{
    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateAsync(PurchaseReturnCreationDto input)
    {
        input.TrimStringFields();
        try
        {
            var command = ReturnAndSalesCommandMapper.ToCommand(input);
            await referenceCoordinator.ValidateWarehouseAsync(command.WarehouseId);

            var order = await purchaseOrderRepository.GetWithLinesAsync(command.PurchaseOrderId)
                ?? throw new PurchaseOrderNotFoundException();

            var materialIds = order.Lines
                .Where(x => !x.IsDeleted && x.MaterialId.HasValue)
                .Select(x => x.MaterialId!.Value)
                .Distinct()
                .ToList();
            command.MaterialLabels = materialIds.Count == 0
                ? new Dictionary<long, Domain.Models.MaterialRef>()
                : await referenceCoordinator.GetMaterialLabelsAsync(materialIds);

            var returnDate = command.ReturnDate ?? DateTime.Now;
            var returnNo = await numberAllocator.AllocateAsync(returnDate);
            var entity = PurchaseReturn.Create(command, order, returnNo.Value);
            await purchaseReturnRepository.InsertAsync(entity);

            return new IdDto(entity.Id);
        }
        catch (PurchaseOrderNotFoundException ex)
        {
            return Problem(HttpStatusCode.NotFound, ex.Message);
        }
        catch (PurchaseReturnDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
        catch (InventorySerialDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult> PostAsync(long purchaseReturnId)
    {
        try
        {
            var purchaseReturn = await purchaseReturnRepository.GetForWriteWithLinesAsync(purchaseReturnId)
                ?? throw new PurchaseReturnNotFoundException();

            var serials = await purchaseReturnRepository.GetSerialsByReturnIdAsync(purchaseReturnId);
            var plan = purchaseReturn.Post(serials.ToList());
            await inventoryCoordinator.ApplyPurchaseReturnPostPlanAsync(plan);
            await purchaseReturnRepository.UpdateAsync(purchaseReturn);

            return ServiceResult();
        }
        catch (PurchaseReturnNotFoundException ex)
        {
            return Problem(HttpStatusCode.NotFound, ex.Message);
        }
        catch (PurchaseReturnDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
        catch (InventorySerialDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
        catch (InventoryDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<PageModelDto<PurchaseReturnDto>> GetPagedAsync(PurchaseReturnSearchDto input)
    {
        input.TrimStringFields();
        var result = await purchaseReturnQuery.SearchAsync(new PurchaseReturnSearchCriteria
        {
            Status = input.Status,
            PurchaseOrderId = input.PurchaseOrderId,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<PurchaseReturnDto>(input);
        }

        return new PageModelDto<PurchaseReturnDto>(input, result.Items.Select(Map).ToList(), result.Total);
    }

    /// <inheritdoc />
    public async Task<PurchaseReturnDto?> GetAsync(long purchaseReturnId)
    {
        var entity = await purchaseReturnRepository.GetWithLinesAsync(purchaseReturnId);
        return entity is null ? null : Map(entity);
    }

    private static PurchaseReturnDto Map(PurchaseReturn entity) => new()
    {
        Id = entity.Id,
        ReturnNo = entity.ReturnNo,
        PurchaseOrderId = entity.PurchaseOrderId,
        SupplierId = entity.SupplierId,
        WarehouseId = entity.WarehouseId,
        Status = entity.Status,
        ReturnDate = entity.ReturnDate,
        PostedTime = entity.PostedTime,
        Remark = entity.Remark,
        Lines = entity.Lines.Where(x => !x.IsDeleted).OrderBy(x => x.LineNo).Select(x => new PurchaseReturnLineDto
        {
            Id = x.Id,
            LineNo = x.LineNo,
            PurchaseOrderLineId = x.PurchaseOrderLineId,
            MaterialId = x.MaterialId,
            ProductId = x.ProductId,
            Qty = x.Qty,
            UomId = x.UomId,
            Remark = x.Remark,
        }).ToList(),
    };
}
