namespace NXAI.SupplyChain.Domain.Exceptions;

public class PurchaseReturnDomainException(string message) : Exception(message);

public sealed class PurchaseReturnNotFoundException() : PurchaseReturnDomainException("采购退货单不存在");
