namespace NXAI.Customer.Application.Contracts.Dtos;

/// <summary>
/// 诊断匹配维度子项创建参数
/// </summary>
public class DiagnosisMatchDimensionItemCreationDto : InputDto
{
    /// <summary>匹配维度 Id</summary>
    public long MatchDimensionId { get; set; }
    /// <summary>编码</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>名称</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>匹配值</summary>
    public string MatchValue { get; set; } = string.Empty;
    /// <summary>匹配显示名</summary>
    public string MatchLabel { get; set; } = string.Empty;
    /// <summary>排序号</summary>
    public int SortNo { get; set; }
    /// <summary>启用状态</summary>
    public bool Status { get; set; } = true;
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 诊断匹配维度子项更新参数
/// </summary>
public class DiagnosisMatchDimensionItemUpdationDto : DiagnosisMatchDimensionItemCreationDto;

/// <summary>
/// 诊断匹配维度子项详情
/// </summary>
[Serializable]
public class DiagnosisMatchDimensionItemDto : DiagnosisMatchDimensionItemCreationDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
}
