using NXAI.Customer.Domain.Aggregates;

namespace NXAI.Customer.Domain.Repositories;

/// <summary>
/// 诊断匹配维度聚合仓储。Application 通过本接口加载/持久化 <see cref="DiagnosisMatchDimension"/>，不直接依赖 EF。
/// </summary>
public interface IDiagnosisMatchDimensionRepository
{
    /// <summary>按主键加载诊断匹配维度，只读查询。</summary>
    Task<DiagnosisMatchDimension?> GetAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>按主键加载诊断匹配维度，用于写库上下文（可跟踪）。</summary>
    Task<DiagnosisMatchDimension?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>检查编码是否已存在（可选排除指定 Id）。</summary>
    Task<bool> ExistsByCodeAsync(string code, long? excludeId, CancellationToken cancellationToken = default);

    /// <summary>按字典编码 + 模态检查是否已存在（可选排除指定 Id）。</summary>
    Task<bool> ExistsByModalityAndDictCodeAsync(string modality, string dictCode, long? excludeId, CancellationToken cancellationToken = default);

    /// <summary>列出引用指定医疗字典编码的推荐类型。</summary>
    Task<List<DiagnosisMatchDimension>> ListByDictCodeAsync(string dictCode, CancellationToken cancellationToken = default);

    /// <summary>插入新诊断匹配维度。</summary>
    Task InsertAsync(DiagnosisMatchDimension entity, CancellationToken cancellationToken = default);

    /// <summary>更新已变更的诊断匹配维度。</summary>
    Task UpdateAsync(DiagnosisMatchDimension entity, CancellationToken cancellationToken = default);

    /// <summary>按主键批量删除诊断匹配维度。</summary>
    Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default);
}
