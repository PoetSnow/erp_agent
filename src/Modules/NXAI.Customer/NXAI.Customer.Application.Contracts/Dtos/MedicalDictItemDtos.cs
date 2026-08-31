namespace NXAI.Customer.Application.Contracts.Dtos;

/// <summary>
/// 医疗字典项创建参数
/// </summary>
public class MedicalDictItemCreationDto : InputDto
{
    /// <summary>字典编码</summary>
    public string DictCode { get; set; } = string.Empty;
    /// <summary>显示标签</summary>
    public string Label { get; set; } = string.Empty;
    /// <summary>字典值</summary>
    public string Value { get; set; } = string.Empty;
    /// <summary>标签类型</summary>
    public string TagType { get; set; } = string.Empty;
    /// <summary>排序号</summary>
    public int Ordinal { get; set; }
    /// <summary>启用状态</summary>
    public bool Status { get; set; } = true;
}

/// <summary>
/// 医疗字典项更新参数
/// </summary>
public class MedicalDictItemUpdationDto : MedicalDictItemCreationDto;

/// <summary>
/// 医疗字典项详情
/// </summary>
[Serializable]
public class MedicalDictItemDto : MedicalDictItemCreationDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
}
