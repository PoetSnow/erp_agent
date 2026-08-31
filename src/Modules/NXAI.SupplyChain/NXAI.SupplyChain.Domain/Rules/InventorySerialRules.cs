using NXAI.SupplyChain.Domain.Constants;
using NXAI.SupplyChain.Domain.Exceptions;
using NXAI.SupplyChain.Domain.Models;

namespace NXAI.SupplyChain.Domain.Rules;

public static class InventorySerialRules
{
    public static void EnsureNotExists(bool exists, string serialNo) =>
        EnsureNotExists(exists, serialNo, "物料");

    public static void EnsureProductNotExists(bool exists, string serialNo)
    {
        if (exists)
        {
            throw new InventorySerialDomainException($"产品序列号[{serialNo}]已存在");
        }
    }

    public static void EnsureNotExists(bool exists, string serialNo, string itemLabel)
    {
        if (exists)
        {
            throw new InventorySerialDomainException($"{itemLabel}序列号[{serialNo}]已存在");
        }
    }

    public static InventorySerialSnapshot EnsureExists(InventorySerialSnapshot? serial, string serialNo)
    {
        if (serial is null)
        {
            throw new InventorySerialDomainException($"序列号[{serialNo}]不存在");
        }

        return serial;
    }

    public static void EnsureForWorkOrderIssue(InventorySerialSnapshot serial, long warehouseId)
    {
        if (serial.Status != InventorySerialStatus.InStock && serial.Status != InventorySerialStatus.Returned)
        {
            throw new InventorySerialDomainException($"物料序列号[{serial.SerialNo}]状态不可领料");
        }

        if (serial.WarehouseId != warehouseId)
        {
            throw new InventorySerialDomainException($"物料序列号[{serial.SerialNo}]不在指定仓库");
        }
    }

    public static void EnsureForSalesOutbound(InventorySerialSnapshot serial, long warehouseId)
    {
        if (serial.Status != InventorySerialStatus.InStock)
        {
            throw new InventorySerialDomainException($"产品序列号[{serial.SerialNo}]状态不可出库");
        }

        if (serial.WarehouseId != warehouseId)
        {
            throw new InventorySerialDomainException($"产品序列号[{serial.SerialNo}]不在指定仓库");
        }
    }

    public static void EnsureForMarkSold(InventorySerialSnapshot serial)
    {
        if (serial.Status != InventorySerialStatus.InStock)
        {
            throw new InventorySerialDomainException($"产品序列号[{serial.SerialNo}]状态不可出库");
        }
    }

    public static void EnsureForMaterialReturn(InventorySerialSnapshot serial, long workOrderId)
    {
        if (serial.Status != InventorySerialStatus.Issued && serial.Status != InventorySerialStatus.Assembled)
        {
            throw new InventorySerialDomainException($"物料序列号[{serial.SerialNo}]状态不可退料");
        }

        if (serial.WorkOrderId.HasValue && serial.WorkOrderId != workOrderId)
        {
            throw new InventorySerialDomainException($"物料序列号[{serial.SerialNo}]不属于该工单");
        }
    }

    public static void EnsureForPurchaseReturn(InventorySerialSnapshot serial)
    {
        if (serial.Status is not (InventorySerialStatus.InStock or InventorySerialStatus.Returned))
        {
            throw new InventorySerialDomainException($"物料序列号[{serial.SerialNo}]状态不可采购退货");
        }
    }

    public static void EnsureForAssemble(InventorySerialSnapshot serial, long workOrderId)
    {
        if (serial.Status != InventorySerialStatus.Issued)
        {
            throw new InventorySerialDomainException($"物料序列号[{serial.SerialNo}]未领料或状态无效");
        }

        if (serial.WorkOrderId != workOrderId)
        {
            throw new InventorySerialDomainException($"物料序列号[{serial.SerialNo}]不属于该工单");
        }
    }

    /// <summary>
    /// 装配校验：已领料可绑；若已装配至同一 Unit 则允许重试（补写组件记录）。
    /// </summary>
    public static void EnsureForAssembleOrRebindToUnit(
        InventorySerialSnapshot serial,
        long workOrderId,
        long productUnitId)
    {
        if (serial.Status == InventorySerialStatus.Assembled
            && serial.ProductUnitId == productUnitId
            && serial.WorkOrderId == workOrderId)
        {
            return;
        }

        EnsureForAssemble(serial, workOrderId);
    }
}
