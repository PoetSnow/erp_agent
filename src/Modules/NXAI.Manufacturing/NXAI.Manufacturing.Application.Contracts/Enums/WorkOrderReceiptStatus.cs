using System.ComponentModel;

namespace NXAI.Manufacturing.Application.Contracts.Enums;

public enum WorkOrderReceiptStatus
{
    [Description("草稿")]
    Draft = 1,

    [Description("已过账")]
    Posted = 2,
}
