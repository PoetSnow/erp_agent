namespace NXAI.Sales.Application.Contracts.Exceptions;

public class SalesFulfillmentException(string message) : Exception(message);

public sealed class SalesFulfillmentNotFoundException() : SalesFulfillmentException("销售订单不存在");
