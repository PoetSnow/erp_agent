namespace NXAI.Manufacturing.Application.Contracts.Dtos;

/// <summary>
/// 创建产品单元
/// </summary>
public class ProductUnitCreationDto : InputDto
{
    /// <summary>生产工单 Id</summary>
    public long WorkOrderId { get; set; }
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 绑定组件
/// </summary>
public class ProductUnitBindComponentDto : InputDto
{
    /// <summary>BOM 行 Id</summary>
    public long BomLineId { get; set; }
    /// <summary>物料 Id</summary>
    public long MaterialId { get; set; }
    /// <summary>组件序列号</summary>
    public string ComponentSn { get; set; } = string.Empty;
    /// <summary>硬件配置 JSON（可选）</summary>
    public string? HardwareProfileJson { get; set; }
}

/// <summary>
/// 批量绑定组件（单次提交绑定多个关键件）
/// </summary>
public class ProductUnitBindComponentsDto : InputDto
{
    /// <summary>待绑定的关键件列表</summary>
    public List<ProductUnitBindComponentItemDto> Components { get; set; } = [];
    /// <summary>硬件配置 JSON（可选，应用于整台 Unit）</summary>
    public string? HardwareProfileJson { get; set; }
}

/// <summary>
/// 批量绑定中的单个关键件
/// </summary>
public class ProductUnitBindComponentItemDto : InputDto
{
    /// <summary>BOM 行 Id</summary>
    public long BomLineId { get; set; }
    /// <summary>物料 Id</summary>
    public long MaterialId { get; set; }
    /// <summary>组件序列号</summary>
    public string ComponentSn { get; set; } = string.Empty;
}

/// <summary>
/// 记录测试结果
/// </summary>
public class ProductUnitTestDto : InputDto
{
    /// <summary>是否通过</summary>
    public bool Passed { get; set; }
    /// <summary>失败原因（未通过时填写）</summary>
    public string FailReason { get; set; } = string.Empty;
}

/// <summary>
/// 封盖（无请求体）
/// </summary>
public class ProductUnitSealDto : InputDto
{
}

/// <summary>
/// 批量生产入库
/// </summary>
public class ProductUnitInboundDto : InputDto
{
    /// <summary>待入库的产品单元 Id 列表</summary>
    public List<long> ProductUnitIds { get; set; } = [];
}

/// <summary>
/// 产品单元详情
/// </summary>
[Serializable]
public class ProductUnitDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
    /// <summary>生产工单 Id</summary>
    public long WorkOrderId { get; set; }
    /// <summary>产品 Id</summary>
    public long ProductId { get; set; }
    /// <summary>BOM Id</summary>
    public long BomId { get; set; }
    /// <summary>产品序列号（封盖后生成）</summary>
    public string? ProductSn { get; set; }
    /// <summary>生命周期状态（1=组装中，2=测试中，3=测试失败，4=返工中，5=测试通过，6=已封盖，7=已入库）</summary>
    public int LifecycleStatus { get; set; }
    /// <summary>硬件配置 JSON</summary>
    public string? HardwareProfileJson { get; set; }
    /// <summary>测试通过时间</summary>
    public DateTime? TestPassedTime { get; set; }
    /// <summary>封盖时间</summary>
    public DateTime? SealedTime { get; set; }
    /// <summary>关联库存入库单 Id</summary>
    public long? StockInboundId { get; set; }
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
}
