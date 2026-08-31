using NXAI.Product.Application.Contracts.Dtos;

namespace NXAI.Product.Application.Contracts.Interfaces;

/// <summary>
/// BOM / 明细 DTO 关联数据填充。
/// </summary>
public interface IBomDtoEnricher
{
    /// <summary>批量填充 BOM 头 DTO 关联产品名称。</summary>
    Task EnrichBomsAsync(IReadOnlyList<BomDto> dtos, CancellationToken cancellationToken = default);

    /// <summary>批量填充 BOM 明细 DTO 关联物料/产品/单位名称。</summary>
    Task EnrichLinesAsync(IReadOnlyList<BomLineDto> dtos, CancellationToken cancellationToken = default);
}
