namespace NXAI.Manufacturing.Domain.Ports;

/// <summary>
/// 成品 Unit SN 分配 Port（Infrastructure 实现，依赖 EF 计数）。
/// </summary>
public interface IProductUnitSnAllocator
{
    /// <summary>分配下一个成品 SN（格式 PUyyyyMMdd####）。</summary>
    Task<string> AllocateAsync(CancellationToken cancellationToken = default);
}
