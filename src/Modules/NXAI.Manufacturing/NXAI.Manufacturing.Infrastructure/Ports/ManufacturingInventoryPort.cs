using NXAI.Manufacturing.Domain.Exceptions;
using NXAI.Manufacturing.Domain.Models;
using NXAI.Manufacturing.Domain.Ports;
using NXAI.SupplyChain.Application.Contracts.Dtos.ManufacturingInventory;
using NXAI.SupplyChain.Application.Contracts.Exceptions;
using NXAI.SupplyChain.Application.Contracts.Interfaces;

namespace NXAI.Manufacturing.Infrastructure.Ports;

/// <summary>
/// <see cref="IManufacturingInventoryPort"/> 实现：将领域请求转为 SC Contracts DTO，并映射库存异常为 Mfg 领域异常。
/// </summary>
/// <param name="manufacturingInventory">供应链 Manufacturing 防腐层服务。</param>
internal sealed class ManufacturingInventoryPort(IManufacturingInventoryService manufacturingInventory) : IManufacturingInventoryPort
{
    /// <inheritdoc />
    public async Task<AssemblySerialRef> GetMaterialSerialAsync(
        long materialId,
        string serialNo,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var serial = await manufacturingInventory.GetMaterialSerialAsync(materialId, serialNo, cancellationToken)
                ?? throw new ProductUnitDomainException($"物料序列号[{serialNo.Trim()}]不存在");

            return new AssemblySerialRef
            {
                Id = serial.Id,
                WorkOrderId = serial.WorkOrderId ?? throw new ProductUnitDomainException($"物料序列号[{serialNo.Trim()}]不属于任何工单"),
            };
        }
        catch (SupplyChainInventoryException ex)
        {
            throw new ProductUnitDomainException(ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task ValidateMaterialSerialForAssembleAsync(
        long workOrderId,
        long materialId,
        string serialNo,
        long productUnitId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await manufacturingInventory.ValidateMaterialSerialForAssembleAsync(
                workOrderId,
                materialId,
                serialNo,
                productUnitId,
                cancellationToken);
        }
        catch (SupplyChainInventoryException ex)
        {
            throw new ProductUnitDomainException(ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task MarkSerialAssembledAsync(
        long workOrderId,
        long materialId,
        string serialNo,
        long productUnitId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await manufacturingInventory.MarkSerialAssembledAsync(
                workOrderId,
                materialId,
                serialNo,
                productUnitId,
                cancellationToken);
        }
        catch (SupplyChainInventoryException ex)
        {
            throw new ProductUnitDomainException(ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task ValidateIssueMaterialsAsync(
        MaterialIssueRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await manufacturingInventory.ValidateIssueMaterialsAsync(ToIssueDto(request), cancellationToken);
        }
        catch (SupplyChainInventoryException ex)
        {
            throw new WorkOrderIssueDomainException(ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task IssueMaterialsAsync(
        MaterialIssueRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await manufacturingInventory.IssueMaterialsAsync(ToIssueDto(request), cancellationToken);
        }
        catch (SupplyChainInventoryException ex)
        {
            throw new WorkOrderIssueDomainException(ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task ValidateMaterialSerialsForIssueAsync(
        long warehouseId,
        long materialId,
        IReadOnlyList<string> serialNos,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await manufacturingInventory.ValidateMaterialSerialsForIssueAsync(
                warehouseId,
                materialId,
                serialNos,
                cancellationToken);
        }
        catch (SupplyChainInventoryException ex)
        {
            throw new WorkOrderIssueDomainException(ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task IssueMaterialSerialsToWorkOrderAsync(
        long workOrderId,
        long warehouseId,
        long materialId,
        IReadOnlyList<string> serialNos,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await manufacturingInventory.IssueMaterialSerialsToWorkOrderAsync(
                workOrderId,
                warehouseId,
                materialId,
                serialNos,
                cancellationToken);
        }
        catch (SupplyChainInventoryException ex)
        {
            throw new WorkOrderIssueDomainException(ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<long?> TryGetMaterialSerialIdAsync(
        long materialId,
        string serialNo,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var serial = await manufacturingInventory.GetMaterialSerialAsync(materialId, serialNo, cancellationToken);
            return serial?.Id;
        }
        catch (SupplyChainInventoryException ex)
        {
            throw new MaterialReturnDomainException(ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task ApplyMaterialReturnPostAsync(
        MaterialReturnPostRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await manufacturingInventory.ApplyMaterialReturnPostAsync(ToReturnPostDto(request), cancellationToken);
        }
        catch (SupplyChainInventoryException ex)
        {
            throw new MaterialReturnDomainException(ex.Message);
        }
    }

    /// <summary>退料过账计划 → SC Contracts DTO。</summary>
    private static MaterialReturnPostDto ToReturnPostDto(MaterialReturnPostRequest request) => new()
    {
        LedgerLines = request.LedgerLines.Select(x => new MaterialReturnLedgerLineDto
        {
            WarehouseId = x.WarehouseId,
            MaterialId = x.MaterialId,
            Qty = x.Qty,
            TransactionType = x.TransactionType,
            BizType = x.BizType,
            BizDocId = x.BizDocId,
            BizDocLineId = x.BizDocLineId,
            TransactionNo = x.TransactionNo,
        }).ToList(),
        ReturnedSerials = request.ReturnedSerials.Select(x => new MaterialReturnSerialBatchDto
        {
            WorkOrderId = x.WorkOrderId,
            WarehouseId = x.WarehouseId,
            MaterialId = x.MaterialId,
            SerialNos = x.SerialNos.ToList(),
        }).ToList(),
    };

    /// <summary>领料请求 → SC Contracts DTO。</summary>
    private static MaterialIssueDto ToIssueDto(MaterialIssueRequest request) => new()
    {
        WarehouseId = request.WarehouseId,
        WarehouseDisplayName = request.WarehouseDisplayName,
        BizDocId = request.BizDocId,
        TransactionNoPrefix = request.TransactionNoPrefix,
        Lines = request.Lines.Select(x => new MaterialIssueLineDto
        {
            MaterialId = x.MaterialId,
            Qty = x.Qty,
            BizDocLineId = x.BizDocLineId,
            SerialNos = x.SerialNos.ToList(),
            MaterialDisplayName = x.MaterialDisplayName,
        }).ToList(),
    };
}
