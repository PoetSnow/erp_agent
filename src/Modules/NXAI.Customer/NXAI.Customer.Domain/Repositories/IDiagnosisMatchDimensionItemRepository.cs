using NXAI.Customer.Domain.Aggregates;

namespace NXAI.Customer.Domain.Repositories;

/// <summary>
/// 诊断匹配维度项仓储。Application 通过本接口加载/持久化 <see cref="DiagnosisMatchDimensionItem"/>，不直接依赖 EF。
/// </summary>
public interface IDiagnosisMatchDimensionItemRepository
{
    /// <summary>按主键加载维度项，只读查询。</summary>
    Task<DiagnosisMatchDimensionItem?> GetAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>按主键加载维度项，用于写库上下文（可跟踪）。</summary>
    Task<DiagnosisMatchDimensionItem?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>检查编码是否已存在（可选排除指定 Id）。</summary>
    Task<bool> ExistsByCodeAsync(string code, long? excludeId, CancellationToken cancellationToken = default);

    /// <summary>列出指定推荐类型下的全部子项。</summary>
    Task<List<DiagnosisMatchDimensionItem>> ListByMatchDimensionIdAsync(long matchDimensionId, CancellationToken cancellationToken = default);

    /// <summary>插入新维度项。</summary>
    Task InsertAsync(DiagnosisMatchDimensionItem entity, CancellationToken cancellationToken = default);

    /// <summary>更新已变更的维度项。</summary>
    Task UpdateAsync(DiagnosisMatchDimensionItem entity, CancellationToken cancellationToken = default);

    /// <summary>按主键批量删除维度项。</summary>
    Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default);
}
