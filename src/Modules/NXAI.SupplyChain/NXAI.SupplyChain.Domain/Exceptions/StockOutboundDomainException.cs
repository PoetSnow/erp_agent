namespace NXAI.SupplyChain.Domain.Exceptions;

public class StockOutboundDomainException(string message) : Exception(message);

public sealed class StockOutboundNotFoundException() : StockOutboundDomainException("出库单不存在");
