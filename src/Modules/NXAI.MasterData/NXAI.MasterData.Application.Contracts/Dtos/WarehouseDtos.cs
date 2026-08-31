namespace NXAI.MasterData.Application.Contracts.Dtos;

/// <summary>
/// 仓库创建参数
/// </summary>
public class WarehouseCreationDto : InputDto
{
    /// <summary>编码</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>名称</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>地址</summary>
    public string Address { get; set; } = string.Empty;
    /// <summary>启用状态</summary>
    public bool Status { get; set; } = true;
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 仓库更新参数
/// </summary>
public class WarehouseUpdationDto : WarehouseCreationDto;

[Serializable]
/// <summary>
/// 仓库详情
/// </summary>
public class WarehouseDto : WarehouseCreationDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
}
