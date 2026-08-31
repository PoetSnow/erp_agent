namespace NXAI.SupplyChain.Domain.Constants;

/// <summary>
/// 序列号库存档案状态
/// </summary>
public static class InventorySerialStatus
{
    public const int InStock = 1;
    public const int Issued = 2;
    public const int Assembled = 3;
    public const int Returned = 4;
    public const int Sold = 5;
    public const int ReturnedToSupplier = 6;
}
