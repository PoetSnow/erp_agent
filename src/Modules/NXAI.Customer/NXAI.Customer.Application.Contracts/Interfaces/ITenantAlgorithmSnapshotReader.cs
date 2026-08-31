using NXAI.Customer.Application.Contracts.Dtos;

namespace NXAI.Customer.Application.Contracts.Interfaces;

/// <summary>
/// 租户本地算法镜像（tn_algorithm_snapshot，Provision 写入，Device 只读）。
/// </summary>
public interface ITenantAlgorithmSnapshotReader
{
    Task<TenantAlgorithmSnapshotDto?> GetActiveByModalityAsync(
        int modality,
        CancellationToken cancellationToken = default);
}
