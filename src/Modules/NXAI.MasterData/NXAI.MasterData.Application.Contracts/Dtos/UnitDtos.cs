namespace NXAI.MasterData.Application.Contracts.Dtos;

/// <summary>
/// 计量单位创建参数
/// </summary>
public class UnitCreationDto : InputDto
{
    /// <summary>编码</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>名称</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>符号</summary>
    public string Symbol { get; set; } = string.Empty;
    /// <summary>启用状态</summary>
    public bool Status { get; set; } = true;
}

/// <summary>
/// 计量单位更新参数
/// </summary>
public class UnitUpdationDto : UnitCreationDto;

[Serializable]
/// <summary>
/// 计量单位详情
/// </summary>
public class UnitDto : UnitCreationDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
}
