namespace NXAI.Customer.Application.Contracts.Dtos;

using NXAI.Customer.Application.Contracts.Enums;

/// <summary>诊断匹配维度子项分页查询</summary>
public class DiagnosisMatchDimensionItemSearchDto : SearchPagedDto
{
    public long? MatchDimensionId { get; set; }
}

/// <summary>医疗字典项分页查询</summary>
public class MedicalDictItemSearchDto : SearchPagedDto
{
    public string? DictCode { get; set; }
}

/// <summary>医疗字典分页查询</summary>
public class MedicalDictSearchDto : SearchPagedDto
{
    /// <summary>诊测类型：tongue / face / pulse</summary>
    public string? Modality { get; set; }

    /// <summary>启用状态；不传表示全部</summary>
    public bool? Status { get; set; }
}

/// <summary>输出维度分页查询</summary>
public class RegulationOutputChannelSearchDto : SearchPagedDto
{
    /// <summary>指定客户 Id</summary>
    public long? CustomerId { get; set; }

    /// <summary>为 true 时仅查平台默认（customerId 为空）</summary>
    public bool PlatformDefaultOnly { get; set; }
}

/// <summary>收费包 SKU 分页查询</summary>
public class RegulationEntitlementSkuSearchDto : SearchPagedDto
{
    public bool? Status { get; set; }
    public RegulationEntitlementSkuScope? SkuScope { get; set; }
}

/// <summary>权益订单分页查询</summary>
public class RegulationEntitlementOrderSearchDto : SearchPagedDto
{
    public long? CustomerId { get; set; }
    public RegulationEntitlementOrderStatus? Status { get; set; }
}

/// <summary>权益授予分页查询</summary>
public class RegulationEntitlementGrantSearchDto : SearchPagedDto
{
    public long? CustomerId { get; set; }
    public RegulationEntitlementGrantStatus? Status { get; set; }
}
