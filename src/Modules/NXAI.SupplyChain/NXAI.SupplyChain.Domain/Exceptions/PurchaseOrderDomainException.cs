namespace NXAI.SupplyChain.Domain.Exceptions;

public class PurchaseOrderDomainException : InvalidOperationException
{
    public PurchaseOrderDomainException(string message) : base(message)
    {
    }
}
