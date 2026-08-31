using NXAI.Customer.Application.Contracts.Enums;

namespace NXAI.Customer.Application.Contracts.Dtos;

/// <summary>
/// 调理策略解析结果（供 AI / 设备侧 HTTP 查询）。
/// </summary>
public class RegulationResolvedDto
{
    /// <summary>命中来源：Customer / Global</summary>
    public RegulationResolveSource Source { get; set; }

    public long? DeviceId { get; set; }

    public long? LegacyCustomerId { get; set; }

    public long? DeviceModelMaterialId { get; set; }

    public RegulationStrategyDto Strategy { get; set; } = new();

    public IReadOnlyList<RegulationMatchRuleBundleDto> Rules { get; set; } = [];
}

/// <summary>
/// 调理策略解析来源
/// </summary>
public enum RegulationResolveSource
{
    Customer = 1,
    Global = 2,
}
