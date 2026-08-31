using NXAI.Customer.Application.Contracts.Enums;

namespace NXAI.Customer.Application.Contracts.Dtos;

/// <summary>
/// 调理推荐输出维度创建参数
/// </summary>
public class RegulationOutputChannelCreationDto : InputDto
{
    /// <summary>编码</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>显示名称</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>输出项类型</summary>
    public RegulationTemplateItemType ItemType { get; set; }
    /// <summary>客户 Id；null=平台默认</summary>
    public long? CustomerId { get; set; }
    /// <summary>排序号</summary>
    public int SortNo { get; set; } = 10;
    /// <summary>启用状态</summary>
    public bool Status { get; set; } = true;
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 调理推荐输出维度更新参数
/// </summary>
public class RegulationOutputChannelUpdationDto : RegulationOutputChannelCreationDto;

/// <summary>
/// 调理推荐输出维度详情
/// </summary>
[Serializable]
public class RegulationOutputChannelDto : RegulationOutputChannelCreationDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
}
