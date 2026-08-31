namespace NXAI.Sales.Domain.Exceptions;

public class SalesOrderDomainException(string message) : Exception(message);

public sealed class SalesOrderNotFoundException() : SalesOrderDomainException("销售订单不存在");
