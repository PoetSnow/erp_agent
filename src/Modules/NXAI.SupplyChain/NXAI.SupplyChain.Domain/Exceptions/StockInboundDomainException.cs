namespace NXAI.SupplyChain.Domain.Exceptions;

public class StockInboundDomainException(string message) : Exception(message);

public sealed class StockInboundNotFoundException()
    : StockInboundDomainException("入库单不存在");
