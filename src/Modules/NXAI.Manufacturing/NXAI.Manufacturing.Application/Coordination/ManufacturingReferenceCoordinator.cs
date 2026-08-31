using NXAI.Manufacturing.Domain.Models;
using NXAI.Manufacturing.Domain.Ports;
using NXAI.Manufacturing.Domain.Rules;

namespace NXAI.Manufacturing.Application.Coordination;

/// <summary>
/// Application 层跨域协调：Reader 加载快照 → Domain Rules 校验/组装 → 将上下文交给聚合根或领料 Manager。
/// </summary>
public sealed class ManufacturingReferenceCoordinator(
    IProductReader productReader,
    IBomReader bomReader,
    IMaterialReader materialReader,
    IWarehouseReader warehouseReader)
{
    /// <summary>创建/更新工单前校验成品、BOM 与仓库主数据。</summary>
    public async Task ValidateWorkOrderReferencesAsync(
        long finishedProductId,
        long bomId,
        long issueWarehouseId,
        long receiptWarehouseId,
        CancellationToken cancellationToken = default)
    {
        var product = await productReader.GetAsync(finishedProductId, cancellationToken)
            ?? throw new Domain.Exceptions.WorkOrderDomainException("生产成品不存在");

        var bom = await bomReader.GetHeaderAsync(bomId, cancellationToken)
            ?? throw new Domain.Exceptions.WorkOrderDomainException("生产 BOM 不存在");

        var issueWarehouse = await warehouseReader.GetAsync(issueWarehouseId, cancellationToken)
            ?? throw new Domain.Exceptions.WorkOrderDomainException("领料仓库不存在");

        var receiptWarehouse = await warehouseReader.GetAsync(receiptWarehouseId, cancellationToken)
            ?? throw new Domain.Exceptions.WorkOrderDomainException("成品入库仓库不存在");

        WorkOrderReferenceRules.Validate(product, bom, issueWarehouse, receiptWarehouse);
    }

    /// <summary>加载成品主数据，不存在则抛领域异常。</summary>
    public async Task<ProductRef> GetProductRequiredAsync(long productId, CancellationToken cancellationToken = default) =>
        await productReader.GetAsync(productId, cancellationToken)
        ?? throw new Domain.Exceptions.ProductUnitDomainException("生产成品不存在");

    /// <summary>校验成品是否允许生产完工入库。</summary>
    public async Task ValidateProductionInboundProductAsync(long productId, CancellationToken cancellationToken = default)
    {
        var product = await GetProductRequiredAsync(productId, cancellationToken);
        WorkOrderReferenceRules.ValidateProductionInboundProduct(product);
    }

    /// <summary>加载 BOM 物料行并转换为领料用明细快照。</summary>
    public async Task<IReadOnlyList<ManufacturingBomLineInfo>> GetManufacturingBomLinesAsync(
        long bomId,
        CancellationToken cancellationToken = default)
    {
        var lines = await bomReader.GetMaterialLinesAsync(bomId, cancellationToken);
        return SerialBomBindRules.ToManufacturingLines(lines);
    }

    /// <summary>加载 BOM 中需绑定 SN 的物料行及物料属性。</summary>
    public async Task<IReadOnlyList<SerialBomBindLine>> GetSerialBomBindLinesAsync(
        long bomId,
        CancellationToken cancellationToken = default)
    {
        var lines = await bomReader.GetMaterialLinesAsync(bomId, cancellationToken);
        var materialIds = lines
            .Where(x => x.MaterialId.HasValue)
            .Select(x => x.MaterialId!.Value)
            .Distinct()
            .ToList();

        var materials = materialIds.Count == 0
            ? new Dictionary<long, MaterialRef>()
            : await materialReader.GetManyAsync(materialIds, cancellationToken);

        return SerialBomBindRules.BuildRequiredLines(lines, materials);
    }

    /// <summary>批量加载物料展示信息（编码/名称/是否序列号管理）。</summary>
    public Task<IReadOnlyDictionary<long, MaterialRef>> GetMaterialLabelsAsync(
        IReadOnlyCollection<long> materialIds,
        CancellationToken cancellationToken = default) =>
        materialReader.GetManyAsync(materialIds, cancellationToken);

    /// <summary>获取仓库展示名（库存不足提示等）。</summary>
    public async Task<string> GetWarehouseDisplayNameAsync(long warehouseId, CancellationToken cancellationToken = default)
    {
        var warehouse = await warehouseReader.GetAsync(warehouseId, cancellationToken);
        return warehouse?.DisplayName ?? string.Empty;
    }

    /// <summary>创建退料单前校验退料仓库主数据是否存在。</summary>
    /// <exception cref="Domain.Exceptions.MaterialReturnDomainException">仓库不存在。</exception>
    public async Task ValidateWarehouseForMaterialReturnAsync(long warehouseId, CancellationToken cancellationToken = default)
    {
        if (await warehouseReader.GetAsync(warehouseId, cancellationToken) is null)
        {
            throw new Domain.Exceptions.MaterialReturnDomainException("退料仓库不存在");
        }
    }
}
