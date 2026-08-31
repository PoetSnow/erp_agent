using NXAI.Manufacturing.Domain.ValueObjects;

namespace NXAI.Manufacturing.Domain.Ports;

/// <summary>生产退料单号分配器（按业务日递增序号）。</summary>
public interface IMaterialReturnNumberAllocator
{
    /// <summary>
    /// 分配下一退料单号，格式见 <see cref="MaterialReturnNumber"/>。
    /// </summary>
    /// <param name="returnDate">退料业务日期。</param>
    /// <param name="cancellationToken">取消令牌。</param>
    Task<MaterialReturnNumber> AllocateAsync(DateTime returnDate, CancellationToken cancellationToken = default);
}
