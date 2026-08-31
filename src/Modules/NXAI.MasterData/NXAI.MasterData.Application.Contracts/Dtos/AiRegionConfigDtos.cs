using NXAI.MasterData.Application.Contracts.Enums;

namespace NXAI.MasterData.Application.Contracts.Dtos;

/// <summary>
/// 算法 Provider 创建参数
/// </summary>
public class AlgorithmProviderCreationDto : InputDto
{
    /// <summary>Provider 编码</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>展示名称</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>诊测模态</summary>
    public AlgorithmModality Modality { get; set; }
    /// <summary>算法服务 URL</summary>
    public string Endpoint { get; set; } = string.Empty;
    /// <summary>扩展配置 JSON</summary>
    public string ConfigJson { get; set; } = string.Empty;
    /// <summary>启用状态</summary>
    public bool Status { get; set; } = true;
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 算法 Provider 更新参数
/// </summary>
public class AlgorithmProviderUpdationDto : AlgorithmProviderCreationDto;

/// <summary>
/// 算法 Provider 详情
/// </summary>
[Serializable]
public class AlgorithmProviderDto : AlgorithmProviderCreationDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
}

/// <summary>
/// 算法切换配置创建参数
/// </summary>
public class AlgorithmConfigCreationDto : InputDto
{
    /// <summary>服务区域 Id</summary>
    public long ServiceRegionId { get; set; }
    /// <summary>诊测模态</summary>
    public AlgorithmModality Modality { get; set; }
    /// <summary>算法 Provider Id</summary>
    public long AlgorithmProviderId { get; set; }
    /// <summary>是否当前生效</summary>
    public bool IsActive { get; set; }
    /// <summary>生效开始</summary>
    public DateTime? EffectiveFrom { get; set; }
    /// <summary>生效结束</summary>
    public DateTime? EffectiveTo { get; set; }
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 算法切换配置更新参数
/// </summary>
public class AlgorithmConfigUpdationDto : AlgorithmConfigCreationDto;

/// <summary>
/// 算法切换配置详情
/// </summary>
[Serializable]
public class AlgorithmConfigDto : AlgorithmConfigCreationDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
    /// <summary>Provider 编码快照</summary>
    public string ProviderCode { get; set; } = string.Empty;
    /// <summary>Provider 名称快照</summary>
    public string ProviderName { get; set; } = string.Empty;
    /// <summary>Endpoint 快照</summary>
    public string Endpoint { get; set; } = string.Empty;
    /// <summary>配置快照</summary>
    public string ConfigJson { get; set; } = string.Empty;
}

/// <summary>
/// 算法切换配置查询
/// </summary>
public class AlgorithmConfigSearchDto : SearchPagedDto
{
    /// <summary>服务区域 Id</summary>
    public long? ServiceRegionId { get; set; }
    /// <summary>诊测模态</summary>
    public AlgorithmModality? Modality { get; set; }
}

/// <summary>
/// ASR 配置创建参数
/// </summary>
public class AsrConfigCreationDto : InputDto
{
    /// <summary>服务区域 Id</summary>
    public long ServiceRegionId { get; set; }
    /// <summary>配置名称</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>ASR WSS 地址</summary>
    public string WssUrl { get; set; } = string.Empty;
    /// <summary>HTTP 校验/回调地址</summary>
    public string HttpEndpoint { get; set; } = string.Empty;
    /// <summary>扩展配置 JSON</summary>
    public string ConfigJson { get; set; } = string.Empty;
    /// <summary>该区域启用配置</summary>
    public bool IsActive { get; set; } = true;
    /// <summary>启用状态</summary>
    public bool Status { get; set; } = true;
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// ASR 配置更新参数
/// </summary>
public class AsrConfigUpdationDto : AsrConfigCreationDto;

/// <summary>
/// ASR 配置详情
/// </summary>
[Serializable]
public class AsrConfigDto : AsrConfigCreationDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
}

/// <summary>
/// ASR 配置查询
/// </summary>
public class AsrConfigSearchDto : SearchPagedDto
{
    /// <summary>服务区域 Id</summary>
    public long? ServiceRegionId { get; set; }
}
