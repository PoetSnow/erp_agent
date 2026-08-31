namespace NXAI.Sales.Application.Contracts.Enums;

/// <summary>
/// 配送方式：快递须填写完整收货信息；非快递（自提/当面交付）可不填。
/// </summary>
public enum SalesOrderDeliveryMode
{
    Express = 1,
    NonExpress = 2,
}
