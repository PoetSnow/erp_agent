namespace NXAI.Customer.Application.Contracts.Dtos;

/// <summary>
/// 医疗字典创建参数
/// </summary>
public class MedicalDictCreationDto : InputDto
{
    /// <summary>编码</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>名称</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>诊测类型（tongue/face/pulse，必填）</summary>
    public string Modality { get; set; } = string.Empty;
    /// <summary>1=单值 2=多值</summary>
    public int Cardinality { get; set; } = 1;
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>启用状态</summary>
    public bool Status { get; set; } = true;
}

/// <summary>
/// 医疗字典更新参数
/// </summary>
public class MedicalDictUpdationDto : MedicalDictCreationDto;

/// <summary>
/// 医疗字典详情
/// </summary>
[Serializable]
public class MedicalDictDto : MedicalDictCreationDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
}
