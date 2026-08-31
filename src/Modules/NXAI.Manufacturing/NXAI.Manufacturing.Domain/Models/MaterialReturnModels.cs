using NXAI.Manufacturing.Domain.Exceptions;

namespace NXAI.Manufacturing.Domain.Models;

/// <summary>
/// 创建生产退料单的领域命令（Application 层组装后传入聚合 <see cref="Aggregates.MaterialReturn.Create"/>）。
/// </summary>
public sealed class MaterialReturnCreationCommand
{
    /// <summary>关联生产工单 Id。</summary>
    public long WorkOrderId { get; init; }

    /// <summary>可选：关联的原领料单 Id。</summary>
    public long? WorkOrderIssueId { get; init; }

    /// <summary>退入仓库 Id。</summary>
    public long WarehouseId { get; init; }

    /// <summary>业务退料日期；null 时由聚合使用当前时间。</summary>
    public DateTime? ReturnDate { get; init; }

    /// <summary>单据备注。</summary>
    public string Remark { get; init; } = string.Empty;

    /// <summary>退料明细行。</summary>
    public List<MaterialReturnLineCommand> Lines { get; init; } = [];

    /// <summary>
    /// Application 加载的物料快照（是否序列号管理等），由 Coordinator 注入，不参与 JSON 序列化。
    /// </summary>
    public IReadOnlyDictionary<long, MaterialRef> MaterialLabels { get; set; } = new Dictionary<long, MaterialRef>();

    /// <summary>
    /// 校验工单、仓库、明细非空等基础不变量。
    /// </summary>
    /// <exception cref="MaterialReturnDomainException">参数无效时抛出。</exception>
    public void EnsureValid()
    {
        if (WorkOrderId <= 0)
        {
            throw new MaterialReturnDomainException("工单 Id 无效");
        }

        if (WarehouseId <= 0)
        {
            throw new MaterialReturnDomainException("仓库 Id 无效");
        }

        if (Lines.Count == 0)
        {
            throw new MaterialReturnDomainException("退料明细不能为空");
        }
    }
}

/// <summary>退料单行命令。</summary>
public sealed class MaterialReturnLineCommand
{
    /// <summary>物料 Id。</summary>
    public long MaterialId { get; init; }

    /// <summary>退料数量。</summary>
    public decimal Qty { get; init; }

    /// <summary>序列号管理物料必填，数量须与 <see cref="Qty"/> 一致。</summary>
    public List<string> SerialNos { get; init; } = [];

    /// <summary>行备注。</summary>
    public string Remark { get; init; } = string.Empty;
}

/// <summary>
/// 退料过账时写入供应链库存流水的一行（由聚合 <see cref="Aggregates.MaterialReturn.Post"/> 生成）。
/// </summary>
public sealed class MaterialReturnLedgerLine
{
    /// <summary>仓库 Id。</summary>
    public long WarehouseId { get; init; }

    /// <summary>物料 Id。</summary>
    public long MaterialId { get; init; }

    /// <summary>入库数量。</summary>
    public decimal Qty { get; init; }

    /// <summary>流水方向：1=入库。</summary>
    public int TransactionType { get; init; }

    /// <summary>业务类型，与 SC <c>StockBizType.MaterialReturn</c> 对齐。</summary>
    public int BizType { get; init; }

    /// <summary>业务单据 Id（退料单主键）。</summary>
    public long BizDocId { get; init; }

    /// <summary>业务单据行 Id。</summary>
    public long BizDocLineId { get; init; }

    /// <summary>流水号（通常为 退料单号-行号）。</summary>
    public string TransactionNo { get; init; } = string.Empty;
}

/// <summary>退料过账时需回库并更新状态的物料序列号批次。</summary>
public sealed class ReturnMaterialSerialCommand
{
    /// <summary>原领出工单 Id（用于校验 SN 归属）。</summary>
    public long WorkOrderId { get; init; }

    /// <summary>退入仓库 Id。</summary>
    public long WarehouseId { get; init; }

    /// <summary>物料 Id。</summary>
    public long MaterialId { get; init; }

    /// <summary>待回库序列号列表。</summary>
    public IReadOnlyList<string> SerialNos { get; init; } = [];
}

/// <summary>
/// 退料单过账计划：聚合状态变更 + 待执行的库存副作用（由 Coordinator 经 Port 提交 SC）。
/// </summary>
public sealed class MaterialReturnPostPlan
{
    /// <summary>过账时间。</summary>
    public DateTime PostedTime { get; init; }

    /// <summary>库存账流水行。</summary>
    public IReadOnlyList<MaterialReturnLedgerLine> LedgerLines { get; init; } = [];

    /// <summary>序列号回库指令。</summary>
    public IReadOnlyList<ReturnMaterialSerialCommand> ReturnedSerials { get; init; } = [];
}

/// <summary>
/// 调用 <see cref="Ports.IManufacturingInventoryPort.ApplyMaterialReturnPostAsync"/> 的请求体。
/// </summary>
public sealed class MaterialReturnPostRequest
{
    /// <summary>库存账流水行。</summary>
    public IReadOnlyList<MaterialReturnLedgerLine> LedgerLines { get; init; } = [];

    /// <summary>序列号回库指令。</summary>
    public IReadOnlyList<ReturnMaterialSerialCommand> ReturnedSerials { get; init; } = [];
}
