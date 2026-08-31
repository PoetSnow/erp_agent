namespace NXAI.Customer.Application.Contracts.Interfaces;

/// <summary>
/// 调理模板 Customer 作用域上下文。
/// 平台：Console 选择客户；租户：Provision 下发的固定 customerId。
/// </summary>
public interface IRegulationCustomerContext
{
    /// <summary>
    /// 租户固定 customerId；平台模式为 <c>null</c>（由 Console 传入）。
    /// </summary>
    long? FixedCustomerId { get; }

    /// <summary>校验 customerId 在当前部署形态下是否有效。</summary>
    Task<bool> ExistsAsync(long customerId, CancellationToken cancellationToken = default);

    /// <summary>解析并规范化模板上的 customerId（租户模式自动注入）。</summary>
    Task<long?> ResolveCustomerIdForScopeAsync(
        Application.Contracts.Enums.RegulationTemplateScopeType scopeType,
        long? requestedCustomerId,
        CancellationToken cancellationToken = default);
}
