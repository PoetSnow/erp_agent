using System.ComponentModel;

namespace NXAI.Manufacturing.Application.Contracts.Enums;

public enum WorkOrderStatus
{
    [Description("草稿")]
    Draft = 1,

    [Description("已下达")]
    Released = 2,

    [Description("生产中")]
    InProgress = 3,

    [Description("已完工")]
    Completed = 4,

    [Description("已关闭")]
    Closed = 5,

    [Description("已取消")]
    Cancelled = 9,
}
