namespace NXAI.Manufacturing.Application.Contracts.Dtos;

/// <summary>
/// 创建生产退料单 API 入参。
/// </summary>
public class MaterialReturnCreationDto
{
    /// <summary>生产工单 Id。</summary>
    public long WorkOrderId { get; set; }

    /// <summary>关联领料单 Id（可选）。</summary>
    public long? WorkOrderIssueId { get; set; }

    /// <summary>退入仓库 Id。</summary>
    public long WarehouseId { get; set; }

    /// <summary>退料业务日期。</summary>
    public DateTime? ReturnDate { get; set; }

    /// <summary>单据备注。</summary>
    public string Remark { get; set; } = string.Empty;

    /// <summary>退料明细行。</summary>
    public List<MaterialReturnLineCreationDto> Lines { get; set; } = [];
}

/// <summary>创建退料单时的明细行入参。</summary>
public class MaterialReturnLineCreationDto
{
    /// <summary>物料 Id。</summary>
    public long MaterialId { get; set; }

    /// <summary>退料数量。</summary>
    public decimal Qty { get; set; }

    /// <summary>序列号管理物料必填。</summary>
    public List<string> SerialNos { get; set; } = [];

    /// <summary>行备注。</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>生产退料单详情 DTO。</summary>
[Serializable]
public class MaterialReturnDto
{
    /// <summary>主键。</summary>
    public long Id { get; set; }

    /// <summary>退料单号。</summary>
    public string ReturnNo { get; set; } = string.Empty;

    /// <summary>生产工单 Id。</summary>
    public long WorkOrderId { get; set; }

    /// <summary>关联领料单 Id。</summary>
    public long? WorkOrderIssueId { get; set; }

    /// <summary>退入仓库 Id。</summary>
    public long WarehouseId { get; set; }

    /// <summary>状态：1=草稿，2=已过账。</summary>
    public int Status { get; set; }

    /// <summary>退料业务日期。</summary>
    public DateTime ReturnDate { get; set; }

    /// <summary>过账时间。</summary>
    public DateTime? PostedTime { get; set; }

    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;

    /// <summary>明细行。</summary>
    public List<MaterialReturnLineDto> Lines { get; set; } = [];
}

/// <summary>退料明细行 DTO。</summary>
[Serializable]
public class MaterialReturnLineDto
{
    /// <summary>行主键。</summary>
    public long Id { get; set; }

    /// <summary>行号。</summary>
    public int LineNo { get; set; }

    /// <summary>物料 Id。</summary>
    public long MaterialId { get; set; }

    /// <summary>退料数量。</summary>
    public decimal Qty { get; set; }

    /// <summary>行备注。</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>生产退料单分页查询条件。</summary>
public class MaterialReturnSearchDto : SearchPagedDto
{
    /// <summary>按状态筛选。</summary>
    public int? Status { get; set; }

    /// <summary>按工单 Id 筛选。</summary>
    public long? WorkOrderId { get; set; }
}
