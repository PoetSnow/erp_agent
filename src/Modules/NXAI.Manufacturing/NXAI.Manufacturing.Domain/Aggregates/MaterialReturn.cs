using NXAI.Infra.IdGenerater.Yitter;
using NXAI.Infra.Repository;
using NXAI.Manufacturing.Domain.Constants;
using NXAI.Manufacturing.Domain.Entities;
using NXAI.Manufacturing.Domain.Exceptions;
using NXAI.Manufacturing.Domain.Models;
using NXAI.Manufacturing.Domain.Rules;

namespace NXAI.Manufacturing.Domain.Aggregates;

/// <summary>
/// 生产退料单聚合根（表 <c>mfg_material_return</c>）。
/// <para>单据归属生产域；过账时的库存/SN 副作用经 Port 由 SupplyChain 执行。</para>
/// </summary>
public class MaterialReturn : EfFullAuditEntity, ISoftDelete
{
    /// <summary>草稿。</summary>
    public const int StatusDraft = 1;

    /// <summary>已过账。</summary>
    public const int StatusPosted = 2;

    /// <summary>库存流水方向：入库。</summary>
    public const int TransactionTypeIn = 1;

    /// <summary>退料单号最大长度。</summary>
    public static readonly int ReturnNo_MaxLength = 32;

    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 512;

    /// <summary>退料单号。</summary>
    public string ReturnNo { get; set; } = string.Empty;

    /// <summary>生产工单 Id。</summary>
    public long WorkOrderId { get; set; }

    /// <summary>关联领料单 Id（可选）。</summary>
    public long? WorkOrderIssueId { get; set; }

    /// <summary>退入仓库 Id。</summary>
    public long WarehouseId { get; set; }

    /// <summary>状态（<see cref="StatusDraft"/> / <see cref="StatusPosted"/>）。</summary>
    public int Status { get; set; }

    /// <summary>业务退料日期。</summary>
    public DateTime ReturnDate { get; set; }

    /// <summary>过账时间。</summary>
    public DateTime? PostedTime { get; set; }

    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;

    /// <summary>软删除标记。</summary>
    public bool IsDeleted { get; set; }

    /// <summary>退料明细行集合。</summary>
    public ICollection<MaterialReturnLine> Lines { get; } = [];

    /// <summary>退料序列号集合（序列号管理物料）。</summary>
    public ICollection<MaterialReturnSerial> Serials { get; } = [];

    /// <summary>
    /// 工厂方法：根据命令创建草稿退料单、明细行及序列号子表。
    /// </summary>
    /// <param name="command">创建命令（须已通过 <see cref="MaterialReturnCreationCommand.EnsureValid"/>）。</param>
    /// <param name="returnNo">已分配的退料单号。</param>
    /// <param name="inventorySerialIds">(物料Id, SN) → 库存序列号档案 Id，由 Application Coordinator 解析。</param>
    /// <returns>草稿聚合实例（尚未持久化）。</returns>
    public static MaterialReturn Create(
        MaterialReturnCreationCommand command,
        string returnNo,
        IReadOnlyDictionary<(long MaterialId, string SerialNo), long?> inventorySerialIds)
    {
        command.EnsureValid();

        var returnDate = command.ReturnDate ?? DateTime.Now;
        var materialReturn = new MaterialReturn
        {
            Id = IdGenerater.GetNextId(),
            ReturnNo = returnNo,
            WorkOrderId = command.WorkOrderId,
            WorkOrderIssueId = command.WorkOrderIssueId,
            WarehouseId = command.WarehouseId,
            Status = StatusDraft,
            ReturnDate = returnDate,
            Remark = command.Remark ?? string.Empty,
        };

        var lineNo = 1;
        foreach (var lineCommand in command.Lines)
        {
            var isSerialManaged = command.MaterialLabels.GetValueOrDefault(lineCommand.MaterialId)?.IsSerialManaged == true;
            if (isSerialManaged)
            {
                MaterialReturnRules.EnsureSerialQtyMatches(lineCommand.SerialNos, lineCommand.Qty);
            }

            var line = new MaterialReturnLine
            {
                Id = IdGenerater.GetNextId(),
                MaterialReturnId = materialReturn.Id,
                LineNo = lineNo++,
                MaterialId = lineCommand.MaterialId,
                Qty = lineCommand.Qty,
                Remark = lineCommand.Remark ?? string.Empty,
            };
            materialReturn.Lines.Add(line);

            foreach (var serialNo in lineCommand.SerialNos.Select(x => x.Trim()))
            {
                inventorySerialIds.TryGetValue((lineCommand.MaterialId, serialNo), out var inventorySerialId);
                materialReturn.Serials.Add(new MaterialReturnSerial
                {
                    Id = IdGenerater.GetNextId(),
                    MaterialReturnId = materialReturn.Id,
                    MaterialReturnLineId = line.Id,
                    MaterialId = lineCommand.MaterialId,
                    SerialNo = serialNo,
                    InventorySerialId = inventorySerialId,
                });
            }
        }

        return materialReturn;
    }

    /// <summary>
    /// 草稿过账：校验状态、生成库存过账计划，并将本聚合标记为已过账。
    /// <para>库存/SN 实际写入由 Application 经 <see cref="IManufacturingInventoryPort"/> 执行。</para>
    /// </summary>
    /// <param name="serials">该退料单下已持久化的序列号子表。</param>
    /// <returns>过账计划（流水 + SN 回库）。</returns>
    /// <exception cref="MaterialReturnDomainException">非草稿状态不可过账。</exception>
    public MaterialReturnPostPlan Post(IReadOnlyList<MaterialReturnSerial> serials)
    {
        if (Status != StatusDraft)
        {
            throw new MaterialReturnDomainException("仅草稿状态的退料单可过账");
        }

        var now = DateTime.Now;
        var ledgerLines = new List<MaterialReturnLedgerLine>();
        var returnedSerials = new List<ReturnMaterialSerialCommand>();

        foreach (var line in Lines.Where(x => !x.IsDeleted).OrderBy(x => x.LineNo))
        {
            var lineSerials = serials
                .Where(x => x.MaterialReturnLineId == line.Id)
                .Select(x => x.SerialNo)
                .ToList();
            if (lineSerials.Count > 0)
            {
                returnedSerials.Add(new ReturnMaterialSerialCommand
                {
                    WorkOrderId = WorkOrderId,
                    WarehouseId = WarehouseId,
                    MaterialId = line.MaterialId,
                    SerialNos = lineSerials,
                });
            }

            ledgerLines.Add(new MaterialReturnLedgerLine
            {
                WarehouseId = WarehouseId,
                MaterialId = line.MaterialId,
                Qty = line.Qty,
                TransactionType = TransactionTypeIn,
                BizType = ManufacturingInventoryBizTypes.MaterialReturn,
                BizDocId = Id,
                BizDocLineId = line.Id,
                TransactionNo = $"{ReturnNo}-{line.LineNo:0000}",
            });
        }

        Status = StatusPosted;
        PostedTime = now;

        return new MaterialReturnPostPlan
        {
            PostedTime = now,
            LedgerLines = ledgerLines,
            ReturnedSerials = returnedSerials,
        };
    }
}
