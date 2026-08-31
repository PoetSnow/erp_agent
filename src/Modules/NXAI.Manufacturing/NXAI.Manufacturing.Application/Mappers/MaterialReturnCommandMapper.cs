using NXAI.Manufacturing.Application.Contracts.Dtos;
using NXAI.Manufacturing.Domain.Models;

namespace NXAI.Manufacturing.Application.Mappers;

/// <summary>
/// 生产退料 API DTO ↔ 领域 Command 映射。
/// </summary>
internal static class MaterialReturnCommandMapper
{
    /// <summary>
    /// 将创建退料单 API 入参转为领域命令。
    /// </summary>
    /// <param name="dto">HTTP 入参。</param>
    /// <returns>领域创建命令。</returns>
    public static MaterialReturnCreationCommand ToCommand(MaterialReturnCreationDto dto) => new()
    {
        WorkOrderId = dto.WorkOrderId,
        WorkOrderIssueId = dto.WorkOrderIssueId,
        WarehouseId = dto.WarehouseId,
        ReturnDate = dto.ReturnDate,
        Remark = dto.Remark?.Trim() ?? string.Empty,
        Lines = dto.Lines.Select(x => new MaterialReturnLineCommand
        {
            MaterialId = x.MaterialId,
            Qty = x.Qty,
            SerialNos = x.SerialNos ?? [],
            Remark = x.Remark?.Trim() ?? string.Empty,
        }).ToList(),
    };
}
