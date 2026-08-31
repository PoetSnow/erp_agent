using NXAI.Manufacturing.Domain.Models;
using NXAI.Shared.Domain;

namespace NXAI.Manufacturing.Domain.Ports;

/// <summary>
/// 供应链库存写/校验端口（跨域副作用，非查询 Policy）。
/// <para>实现位于 Infrastructure，内部调用 <c>IManufacturingInventoryService</c> 防腐层。</para>
/// </summary>
public interface IManufacturingInventoryPort : IDomainService
{
    /// <summary>按物料与序列号查询库存 SN，并校验可用于 Unit 装配（须已领至工单）。</summary>
    Task<AssemblySerialRef> GetMaterialSerialAsync(
        long materialId,
        string serialNo,
        CancellationToken cancellationToken = default);

    /// <summary>校验物料 SN 是否可装配至 Unit（不更新状态）。</summary>
    Task ValidateMaterialSerialForAssembleAsync(
        long workOrderId,
        long materialId,
        string serialNo,
        long productUnitId,
        CancellationToken cancellationToken = default);

    /// <summary>将物料 SN 标记为已装配至指定 ProductUnit。</summary>
    Task MarkSerialAssembledAsync(
        long workOrderId,
        long materialId,
        string serialNo,
        long productUnitId,
        CancellationToken cancellationToken = default);

    /// <summary>校验领料库存是否充足（不扣账）。</summary>
    Task ValidateIssueMaterialsAsync(
        MaterialIssueRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>执行领料扣账并写库存流水。</summary>
    Task IssueMaterialsAsync(
        MaterialIssueRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>校验物料 SN 是否可用于从指定仓库领出至工单。</summary>
    Task ValidateMaterialSerialsForIssueAsync(
        long warehouseId,
        long materialId,
        IReadOnlyList<string> serialNos,
        CancellationToken cancellationToken = default);

    /// <summary>将物料 SN 状态更新为已领至工单（Issued）。</summary>
    Task IssueMaterialSerialsToWorkOrderAsync(
        long workOrderId,
        long warehouseId,
        long materialId,
        IReadOnlyList<string> serialNos,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 尝试解析库存序列号档案 Id（创建退料单时挂接 <c>InventorySerialId</c>，不存在则返回 null）。
    /// </summary>
    Task<long?> TryGetMaterialSerialIdAsync(
        long materialId,
        string serialNo,
        CancellationToken cancellationToken = default);

    /// <summary>执行生产退料过账：写入库流水 + SN 回库。</summary>
    Task ApplyMaterialReturnPostAsync(
        MaterialReturnPostRequest request,
        CancellationToken cancellationToken = default);
}
