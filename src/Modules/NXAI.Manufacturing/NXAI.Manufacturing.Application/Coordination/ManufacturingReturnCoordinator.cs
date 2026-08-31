using NXAI.Manufacturing.Domain.Models;
using NXAI.Manufacturing.Domain.Ports;

namespace NXAI.Manufacturing.Application.Coordination;

/// <summary>
/// 生产退料跨域协调器：解析库存序列号 Id、委托供应链 Port 执行退料过账副作用。
/// <para>读校验在 Domain Rules；写库存仅在过账时经 <see cref="IManufacturingInventoryPort"/>。</para>
/// </summary>
/// <param name="inventoryPort">供应链库存防腐层端口。</param>
public sealed class ManufacturingReturnCoordinator(IManufacturingInventoryPort inventoryPort)
{
    /// <summary>
    /// 为创建退料单解析各 (物料, SN) 对应的库存序列号档案 Id（可为 null，表示创建时尚未建档）。
    /// </summary>
    /// <param name="command">退料创建命令（含各行 SerialNos）。</param>
    /// <param name="cancellationToken">取消令牌。</param>
    /// <returns>字典键为 (MaterialId, SerialNo)，值为 InventorySerialId。</returns>
    public async Task<Dictionary<(long MaterialId, string SerialNo), long?>> ResolveMaterialSerialIdsAsync(
        MaterialReturnCreationCommand command,
        CancellationToken cancellationToken = default)
    {
        var result = new Dictionary<(long MaterialId, string SerialNo), long?>();
        foreach (var line in command.Lines)
        {
            foreach (var serialNo in line.SerialNos.Select(x => x.Trim()))
            {
                var key = (line.MaterialId, serialNo);
                if (result.ContainsKey(key))
                {
                    continue;
                }

                var serialId = await inventoryPort.TryGetMaterialSerialIdAsync(line.MaterialId, serialNo, cancellationToken);
                result[key] = serialId;
            }
        }

        return result;
    }

    /// <summary>
    /// 将聚合生成的过账计划提交供应链：写库存流水 + 序列号回库。
    /// </summary>
    /// <param name="plan">由 <see cref="Aggregates.MaterialReturn.Post"/> 返回的计划。</param>
    /// <param name="cancellationToken">取消令牌。</param>
    public Task PostReturnInventoryAsync(
        MaterialReturnPostPlan plan,
        CancellationToken cancellationToken = default) =>
        inventoryPort.ApplyMaterialReturnPostAsync(
            new MaterialReturnPostRequest
            {
                LedgerLines = plan.LedgerLines,
                ReturnedSerials = plan.ReturnedSerials,
            },
            cancellationToken);
}
