namespace NXAI.Manufacturing.Application.Contracts.Dtos;

/// <summary>
/// 创建生产工单
/// </summary>
public class WorkOrderCreationDto : InputDto
{
    /// <summary>工单号</summary>
    public string WorkOrderNo { get; set; } = string.Empty;
    /// <summary>成品产品 Id</summary>
    public long FinishedProductId { get; set; }
    /// <summary>BOM Id</summary>
    public long BomId { get; set; }
    /// <summary>计划生产数量</summary>
    public decimal PlannedQty { get; set; }
    /// <summary>领料仓库 Id</summary>
    public long IssueWarehouseId { get; set; }
    /// <summary>完工入库仓库 Id</summary>
    public long ReceiptWarehouseId { get; set; }
    /// <summary>计划开工日期</summary>
    public DateTime? PlannedStartDate { get; set; }
    /// <summary>计划完工日期</summary>
    public DateTime? PlannedEndDate { get; set; }
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 更新生产工单
/// </summary>
public class WorkOrderUpdationDto : WorkOrderCreationDto
{
    /// <summary>工单状态</summary>
    public int Status { get; set; }
}

/// <summary>
/// 生产工单详情
/// </summary>
[Serializable]
public class WorkOrderDto : WorkOrderUpdationDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
    /// <summary>已完工数量</summary>
    public decimal CompletedQty { get; set; }
    /// <summary>实际开工时间</summary>
    public DateTime? ActualStartTime { get; set; }
    /// <summary>实际完工时间</summary>
    public DateTime? ActualEndTime { get; set; }
}

/// <summary>
/// 创建领料单
/// </summary>
public class WorkOrderIssueCreationDto : InputDto
{
    /// <summary>生产工单 Id</summary>
    public long WorkOrderId { get; set; }
    /// <summary>领料日期</summary>
    public DateTime? IssueDate { get; set; }
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 领料单分页查询
/// </summary>
public class WorkOrderIssueSearchDto : SearchPagedDto
{
    /// <summary>状态筛选</summary>
    public int? Status { get; set; }
    /// <summary>生产工单 Id 筛选</summary>
    public long? WorkOrderId { get; set; }
}

/// <summary>
/// 更新草稿领料单（调整本次领料数量）
/// </summary>
public class WorkOrderIssueUpdationDto : InputDto
{
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>明细行数量</summary>
    public List<WorkOrderIssueLineQtyDto> Lines { get; set; } = [];
}

/// <summary>
/// 领料行数量调整
/// </summary>
public class WorkOrderIssueLineQtyDto
{
    /// <summary>领料明细行 Id</summary>
    public long IssueLineId { get; set; }
    /// <summary>本次实领数量</summary>
    public decimal IssuedQty { get; set; }
    /// <summary>草稿序列号（序列号物料）</summary>
    public List<string> SerialNos { get; set; } = [];
}

/// <summary>
/// 领料过账参数（序列号物料须指定 SN，可覆盖本次领料数量）
/// </summary>
public class WorkOrderIssuePostDto : InputDto
{
    /// <summary>领料行过账明细</summary>
    public List<WorkOrderIssueLinePostDto> Lines { get; set; } = [];
}

/// <summary>
/// 领料行过账明细
/// </summary>
public class WorkOrderIssueLinePostDto
{
    /// <summary>领料明细行 Id</summary>
    public long IssueLineId { get; set; }
    /// <summary>本次实领数量（可选，不传则使用草稿数量）</summary>
    public decimal? IssuedQty { get; set; }
    /// <summary>序列号列表</summary>
    public List<string> SerialNos { get; set; } = [];
}

/// <summary>
/// 领料单详情
/// </summary>
[Serializable]
public class WorkOrderIssueDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
    /// <summary>领料单号</summary>
    public string IssueNo { get; set; } = string.Empty;
    /// <summary>生产工单 Id</summary>
    public long WorkOrderId { get; set; }
    /// <summary>生产工单号</summary>
    public string WorkOrderNo { get; set; } = string.Empty;
    /// <summary>状态</summary>
    public int Status { get; set; }
    /// <summary>领料仓库 Id</summary>
    public long WarehouseId { get; set; }
    /// <summary>领料日期</summary>
    public DateTime IssueDate { get; set; }
    /// <summary>过账时间</summary>
    public DateTime? PostedTime { get; set; }
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>领料明细行</summary>
    public List<WorkOrderIssueLineDto> Lines { get; set; } = [];
}

/// <summary>
/// 领料明细行
/// </summary>
[Serializable]
public class WorkOrderIssueLineDto
{
    /// <summary>明细行主键</summary>
    public long Id { get; set; }
    /// <summary>行号</summary>
    public int LineNo { get; set; }
    /// <summary>物料 Id</summary>
    public long MaterialId { get; set; }
    /// <summary>BOM 明细行 Id</summary>
    public long? BomLineId { get; set; }
    /// <summary>工单总需求数量（BOM×计划量）</summary>
    public decimal RequiredQty { get; set; }
    /// <summary>已过账累计数量（不含本单草稿）</summary>
    public decimal PostedQty { get; set; }
    /// <summary>可领余量（RequiredQty - PostedQty）</summary>
    public decimal RemainingQty { get; set; }
    /// <summary>本次实领数量</summary>
    public decimal IssuedQty { get; set; }
    /// <summary>计量单位 Id</summary>
    public long UomId { get; set; }
    /// <summary>已过账序列号（或草稿待过账 SN）</summary>
    public List<string> SerialNos { get; set; } = [];
}

/// <summary>
/// 创建完工入库单（legacy，已废弃；请使用 ProductUnits 批量成品入库）
/// </summary>
[Obsolete("请使用 POST /api/console/manufacturing/ProductUnits/production-inbound")]
public class WorkOrderReceiptCreationDto : InputDto
{
    /// <summary>生产工单 Id</summary>
    public long WorkOrderId { get; set; }
    /// <summary>入库数量</summary>
    public decimal ReceiptQty { get; set; }
    /// <summary>入库日期</summary>
    public DateTime? ReceiptDate { get; set; }
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 完工入库单详情
/// </summary>
[Serializable]
public class WorkOrderReceiptDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
    /// <summary>完工入库单号</summary>
    public string ReceiptNo { get; set; } = string.Empty;
    /// <summary>生产工单 Id</summary>
    public long WorkOrderId { get; set; }
    /// <summary>入库仓库 Id</summary>
    public long WarehouseId { get; set; }
    /// <summary>入库数量</summary>
    public decimal ReceiptQty { get; set; }
    /// <summary>入库日期</summary>
    public DateTime ReceiptDate { get; set; }
    /// <summary>关联库存入库单 Id</summary>
    public long? StockInboundId { get; set; }
    /// <summary>状态</summary>
    public int Status { get; set; }
    /// <summary>过账时间</summary>
    public DateTime? PostedTime { get; set; }
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
}
