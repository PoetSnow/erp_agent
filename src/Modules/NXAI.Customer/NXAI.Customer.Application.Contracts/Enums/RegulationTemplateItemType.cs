using System.ComponentModel;

namespace NXAI.Customer.Application.Contracts.Enums;

/// <summary>
/// 调理方案输出项类型（模板定义「输出哪些类别」，具体建议文案由诊断 AI 生成）
/// </summary>
public enum RegulationTemplateItemType
{
    /// <summary>
    /// 产品（可关联物料/设备/耗材）
    /// </summary>
    [Description("产品")]
    Product = 1,

    /// <summary>
    /// 食疗
    /// </summary>
    [Description("食疗")]
    FoodTherapy = 2,

    /// <summary>
    /// 中药
    /// </summary>
    [Description("中药")]
    ChineseMedicine = 3,

    /// <summary>
    /// 针灸
    /// </summary>
    [Description("针灸")]
    Acupuncture = 4,

    /// <summary>
    /// 按摩
    /// </summary>
    [Description("按摩")]
    Massage = 5,

    /// <summary>
    /// 理疗
    /// </summary>
    [Description("理疗")]
    PhysicalTherapy = 6
}
