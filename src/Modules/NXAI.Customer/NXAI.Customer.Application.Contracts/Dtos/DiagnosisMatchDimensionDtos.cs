namespace NXAI.Customer.Application.Contracts.Dtos;

/// <summary>
/// 诊断匹配维度创建参数
/// </summary>
public class DiagnosisMatchDimensionCreationDto : InputDto
{
    /// <summary>编码</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>名称</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>字典编码</summary>
    public string DictCode { get; set; } = string.Empty;
    /// <summary>报告字段键</summary>
    public string ReportFieldKey { get; set; } = string.Empty;
    /// <summary>模态 tongue/face/pulse/derived</summary>
    public string Modality { get; set; } = string.Empty;
    /// <summary>1=single 2=multiple</summary>
    public int Cardinality { get; set; } = 1;
    /// <summary>1=vendor 2=llm 3=computed</summary>
    public int ValueSource { get; set; } = 1;
    /// <summary>父维度 Id</summary>
    public long? ParentDimensionId { get; set; }
    /// <summary>排序号</summary>
    public int SortNo { get; set; }
    /// <summary>启用状态</summary>
    public bool Status { get; set; } = true;
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 诊断匹配维度更新参数
/// </summary>
public class DiagnosisMatchDimensionUpdationDto : DiagnosisMatchDimensionCreationDto;

/// <summary>
/// 诊断匹配维度详情
/// </summary>
[Serializable]
public class DiagnosisMatchDimensionDto : DiagnosisMatchDimensionCreationDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
}
