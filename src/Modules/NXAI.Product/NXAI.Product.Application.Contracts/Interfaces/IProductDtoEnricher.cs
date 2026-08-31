using NXAI.Product.Application.Contracts.Dtos;

namespace NXAI.Product.Application.Contracts.Interfaces;

/// <summary>
/// 产品 DTO 关联数据填充。
/// </summary>
public interface IProductDtoEnricher
{
    /// <summary>批量填充产品 DTO 关联主数据名称。</summary>
    Task EnrichAsync(IReadOnlyList<ProductDto> dtos, CancellationToken cancellationToken = default);
}
