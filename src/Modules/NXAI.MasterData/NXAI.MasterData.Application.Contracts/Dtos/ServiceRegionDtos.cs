namespace NXAI.MasterData.Application.Contracts.Dtos;

/// <summary>
/// 服务区域创建参数
/// </summary>
public class ServiceRegionCreationDto : InputDto
{
    /// <summary>区域编码</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>区域名称</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Device/API Host</summary>
    public string ApiBaseUrl { get; set; } = string.Empty;
    /// <summary>Portal/H5 Host</summary>
    public string PortalBaseUrl { get; set; } = string.Empty;
    /// <summary>App UI 配置 JSON</summary>
    public string AppUiProfile { get; set; } = string.Empty;
    /// <summary>是否默认区域</summary>
    public bool IsDefault { get; set; }
    /// <summary>启用状态</summary>
    public bool Status { get; set; } = true;
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 服务区域更新参数
/// </summary>
public class ServiceRegionUpdationDto : ServiceRegionCreationDto;

[Serializable]
/// <summary>
/// 服务区域详情
/// </summary>
public class ServiceRegionDto : ServiceRegionCreationDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
}
