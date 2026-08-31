using NXAI.Manufacturing.Domain.Constants;
using NXAI.Manufacturing.Domain.Entities;
using NXAI.Manufacturing.Domain.Exceptions;
using NXAI.Manufacturing.Domain.Models;

namespace NXAI.Manufacturing.Domain.Services;

/// <summary>从 Unit 关键件组件解析安卓主板与脉诊主板 SN。</summary>
public static class ProductUnitBoardSerialResolver
{
    /// <summary>按组件类型或物料名称识别并返回双主板 SN。</summary>
    public static (string AndroidSn, string PulseSn) Resolve(
        IReadOnlyList<ProductUnitComponent> components,
        IReadOnlyDictionary<long, MaterialRef> materialLabels)
    {
        if (components.Count == 0)
        {
            throw new ProductUnitDomainException("Unit 未绑定关键件 SN，无法注册设备档案");
        }

        string? androidSn = null;
        string? pulseSn = null;

        foreach (var component in components)
        {
            materialLabels.TryGetValue(component.MaterialId, out var material);
            var label = $"{material?.Code} {material?.Name}".ToLowerInvariant();
            var sn = component.ComponentSn.Trim();

            if (component.ComponentType == ProductUnitComponentTypes.Mainboard
                || label.Contains("安卓") || label.Contains("android"))
            {
                androidSn = sn;
                continue;
            }

            if (component.ComponentType == ProductUnitComponentTypes.Sensor
                || label.Contains("脉诊") || label.Contains("pulse") || label.Contains("传感器"))
            {
                pulseSn = sn;
            }
        }

        if (androidSn is null || pulseSn is null)
        {
            var ordered = components.OrderBy(x => x.BomLineId).ToList();
            if (ordered.Count >= 2)
            {
                androidSn ??= ordered[0].ComponentSn.Trim();
                pulseSn ??= ordered[1].ComponentSn.Trim();
            }
        }

        if (androidSn is null || pulseSn is null)
        {
            throw new ProductUnitDomainException("无法识别安卓主板与脉诊主板 SN，请检查 BOM 绑定");
        }

        return (androidSn, pulseSn);
    }
}
