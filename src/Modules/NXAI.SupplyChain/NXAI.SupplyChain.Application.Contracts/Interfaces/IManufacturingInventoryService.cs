using NXAI.SupplyChain.Application.Contracts.Dtos.ManufacturingInventory;

namespace NXAI.SupplyChain.Application.Contracts.Interfaces;

/// <summary>
/// Manufacturing 模块库存/入库防腐层（领料、序列号、生产入库）
/// </summary>
public interface IManufacturingInventoryService : IAppService
{
    /// <summary>
    /// 执行物料领料（扣减库存并记录流水）
    /// </summary>
    Task IssueMaterialsAsync(MaterialIssueDto dto, CancellationToken cancellationToken = default);

    /// <summary>
    /// 校验物料领料请求（不扣减库存）
    /// </summary>
    Task ValidateIssueMaterialsAsync(MaterialIssueDto dto, CancellationToken cancellationToken = default);

    /// <summary>
    /// 校验物料序列号是否可用于领料
    /// </summary>
    Task ValidateMaterialSerialsForIssueAsync(
        long warehouseId,
        long materialId,
        IReadOnlyList<string> serialNos,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 将物料序列号领出至工单
    /// </summary>
    Task IssueMaterialSerialsToWorkOrderAsync(
        long workOrderId,
        long warehouseId,
        long materialId,
        IReadOnlyList<string> serialNos,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 按物料与序列号查询库存序列号引用
    /// </summary>
    Task<InventorySerialRefDto?> GetMaterialSerialAsync(
        long materialId,
        string serialNo,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 校验物料序列号是否可装配至指定 Unit（不更新状态）。
    /// </summary>
    Task ValidateMaterialSerialForAssembleAsync(
        long workOrderId,
        long materialId,
        string serialNo,
        long productUnitId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 标记物料序列号已装配至产品单元
    /// </summary>
    Task MarkSerialAssembledAsync(
        long workOrderId,
        long materialId,
        string serialNo,
        long productUnitId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 创建生产入库单（草稿）
    /// </summary>
    Task<long> CreateProductionInboundDraftAsync(
        ProductionInboundCreationDto dto,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 采购入库单过账
    /// </summary>
    Task PostStockInboundAsync(long stockInboundId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 生产入库过账（按产品序列号）
    /// </summary>
    Task PostProductionInboundWithSerialsAsync(
        long stockInboundId,
        IReadOnlyList<string> productSerialNos,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 生产退料过账（增加库存、更新序列号状态）
    /// </summary>
    Task ApplyMaterialReturnPostAsync(
        MaterialReturnPostDto dto,
        CancellationToken cancellationToken = default);
}
