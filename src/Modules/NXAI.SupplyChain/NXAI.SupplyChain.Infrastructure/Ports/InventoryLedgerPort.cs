using Microsoft.EntityFrameworkCore;
using NXAI.Infra.IdGenerater.Yitter;
using NXAI.Infra.Repository;
using NXAI.SupplyChain.Domain.Constants;
using NXAI.SupplyChain.Domain.Entities;
using NXAI.SupplyChain.Domain.Models;
using NXAI.SupplyChain.Domain.Ports;

namespace NXAI.SupplyChain.Infrastructure.Ports;

internal sealed class InventoryLedgerPort(
    IEfBasicRepository<InventoryBalance> inventoryBalanceRepo,
    IEfBasicRepository<StockTransaction> stockTransactionRepo) : IInventoryLedgerPort
{
    /// <inheritdoc />
    public async Task ApplyLineAsync(InventoryLedgerLineCommand line, CancellationToken cancellationToken = default)
    {
        if (line.TransactionType == 1)
        {
            await ApplyInboundAsync(line, cancellationToken);
        }
        else
        {
            await ApplyOutboundAsync(line, cancellationToken);
        }
    }

    private async Task ApplyInboundAsync(InventoryLedgerLineCommand line, CancellationToken cancellationToken)
    {
        var balance = await FindBalanceForWriteAsync(line, cancellationToken);

        decimal beforeQty = 0;
        if (balance is null)
        {
            balance = new InventoryBalance
            {
                Id = IdGenerater.GetNextId(),
                WarehouseId = line.WarehouseId,
                MaterialId = line.MaterialId,
                ProductId = line.ProductId,
                QtyOnHand = line.Qty,
                QtyReserved = 0,
                Version = 0,
            };
            await inventoryBalanceRepo.InsertAsync(balance, cancellationToken);
        }
        else
        {
            beforeQty = balance.QtyOnHand;
            balance.QtyOnHand += line.Qty;
            balance.Version += 1;
            await inventoryBalanceRepo.UpdateAsync(balance, cancellationToken);
        }

        await stockTransactionRepo.InsertAsync(BuildTransaction(line, beforeQty, balance.QtyOnHand), cancellationToken);
    }

    private async Task ApplyOutboundAsync(InventoryLedgerLineCommand line, CancellationToken cancellationToken)
    {
        var balance = await FindBalanceForWriteAsync(line, cancellationToken)
            ?? throw new InvalidOperationException("库存记录不存在，无法扣减");

        var beforeQty = balance.QtyOnHand;
        balance.QtyOnHand -= line.Qty;
        balance.Version += 1;
        await inventoryBalanceRepo.UpdateAsync(balance, cancellationToken);
        await stockTransactionRepo.InsertAsync(BuildTransaction(line, beforeQty, balance.QtyOnHand), cancellationToken);
    }

    private async Task<InventoryBalance?> FindBalanceForWriteAsync(
        InventoryLedgerLineCommand line,
        CancellationToken cancellationToken)
    {
        if (line.MaterialId.HasValue)
        {
            return await inventoryBalanceRepo
                .Where(x => x.WarehouseId == line.WarehouseId && x.MaterialId == line.MaterialId, writeDb: true, noTracking: false)
                .FirstOrDefaultAsync(cancellationToken);
        }

        if (line.ProductId.HasValue)
        {
            return await inventoryBalanceRepo
                .Where(x => x.WarehouseId == line.WarehouseId && x.ProductId == line.ProductId, writeDb: true, noTracking: false)
                .FirstOrDefaultAsync(cancellationToken);
        }

        throw new InvalidOperationException("库存行缺少物料或产品");
    }

    private static StockTransaction BuildTransaction(InventoryLedgerLineCommand line, decimal beforeQty, decimal afterQty) =>
        new()
        {
            Id = IdGenerater.GetNextId(),
            TransactionNo = line.TransactionNo,
            WarehouseId = line.WarehouseId,
            MaterialId = line.MaterialId,
            ProductId = line.ProductId,
            TransactionType = line.TransactionType,
            BizType = line.BizType,
            BizDocId = line.BizDocId,
            BizDocLineId = line.BizDocLineId,
            Qty = line.Qty,
            BeforeQty = beforeQty,
            AfterQty = afterQty,
            TransactionTime = DateTime.Now,
            Remark = line.Remark,
        };
}
