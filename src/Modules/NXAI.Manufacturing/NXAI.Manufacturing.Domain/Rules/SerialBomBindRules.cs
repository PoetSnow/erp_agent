using NXAI.Manufacturing.Domain.Models;

namespace NXAI.Manufacturing.Domain.Rules;

/// <summary>BOM 序列号绑定规则：从 BOM 行快照推导领料/绑件所需信息。</summary>
public static class SerialBomBindRules
{
    /// <summary>BOM 物料行类型常量。</summary>
    public const int BomLineTypeMaterial = 1;

    /// <summary>将 BOM 物料行转换为领料用制造明细快照。</summary>
    public static IReadOnlyList<ManufacturingBomLineInfo> ToManufacturingLines(IReadOnlyList<BomMaterialLineRef> lines) =>
        lines
            .Where(x => x.MaterialId.HasValue)
            .OrderBy(x => x.SortNo)
            .Select(x => new ManufacturingBomLineInfo
            {
                Id = x.Id,
                BomId = x.BomId,
                MaterialId = x.MaterialId,
                Qty = x.Qty,
                LossRate = x.LossRate,
                UomId = x.UomId,
                SortNo = x.SortNo,
            })
            .ToList();

    /// <summary>筛选需绑定 SN 的 BOM 行并组装展示信息。</summary>
    public static IReadOnlyList<SerialBomBindLine> BuildRequiredLines(
        IReadOnlyList<BomMaterialLineRef> bomLines,
        IReadOnlyDictionary<long, MaterialRef> materials)
    {
        var result = new List<SerialBomBindLine>();
        foreach (var line in bomLines
                     .Where(x => x.BomId > 0
                         && x.LineType == BomLineTypeMaterial
                         && x.MaterialId.HasValue
                         && !x.IsOptional)
                     .OrderBy(x => x.SortNo))
        {
            if (!materials.TryGetValue(line.MaterialId!.Value, out var material) || !material.IsSerialManaged)
            {
                continue;
            }

            var displayName = !string.IsNullOrWhiteSpace(line.MaterialCode)
                ? $"{line.MaterialCode} - {line.MaterialName}"
                : material.DisplayName;

            result.Add(new SerialBomBindLine
            {
                BomLineId = line.Id,
                MaterialId = line.MaterialId!.Value,
                DisplayName = displayName,
            });
        }

        return result;
    }
}
