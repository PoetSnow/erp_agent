namespace NXAI.Sales.Domain.Ports;

/// <summary>
/// 销售出库阻断读 Port：查询销售单是否存在进行中的出库单。
/// </summary>
public interface IOutboundBlockReader
{
    /// <summary>判断销售单是否存在未完结的出库单。</summary>
    Task<bool> HasActiveOutboundAsync(long salesOrderId, CancellationToken cancellationToken = default);
}
