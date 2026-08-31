namespace NXAI.SupplyChain.Domain.Exceptions;

public sealed class PurchaseOrderNotFoundException : PurchaseOrderDomainException
{
    public PurchaseOrderNotFoundException() : base("采购单不存在")
    {
    }
}
