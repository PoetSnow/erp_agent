using System.ComponentModel;

namespace NXAI.MasterData.Application.Contracts.Enums;

/// <summary>
/// 物料类型
/// </summary>
public enum MaterialType
{
    /// <summary>
    /// 原材料（电阻、线材、包装等）
    /// </summary>
    [Description("原材料")]
    RawMaterial = 1,

    /// <summary>
    /// 组件（可单独采购、库存、进 BOM 的子件）
    /// </summary>
    [Description("组件")]
    Component = 2,

    /// <summary>
    /// 半成品（生产过程中的中间组装体）
    /// </summary>
    [Description("半成品")]
    SemiFinished = 3,

    /// <summary>
    /// 设备型号（历史遗留；新建成品请使用「产品管理」，勿在此建成品）
    /// </summary>
    [Description("设备型号")]
    DeviceModel = 4,

    /// <summary>
    /// 耗材（电极片、试纸等消耗品）
    /// </summary>
    [Description("耗材")]
    Consumable = 5,

    /// <summary>
    /// 备件（售后维修替换件）
    /// </summary>
    [Description("备件")]
    SparePart = 6
}
