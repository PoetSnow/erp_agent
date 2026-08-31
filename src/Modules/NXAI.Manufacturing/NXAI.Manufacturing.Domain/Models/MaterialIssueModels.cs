namespace NXAI.Manufacturing.Domain.Models;

public sealed class MaterialIssueRequest
{
    public long WarehouseId { get; init; }
    public string WarehouseDisplayName { get; init; } = string.Empty;
    public long BizDocId { get; init; }
    public string TransactionNoPrefix { get; init; } = string.Empty;
    public IReadOnlyList<MaterialIssueLineRequest> Lines { get; init; } = [];
}

public sealed class MaterialIssueLineRequest
{
    public long MaterialId { get; init; }
    public decimal Qty { get; init; }
    public long BizDocLineId { get; init; }
    public IReadOnlyList<string> SerialNos { get; init; } = [];
    public string MaterialDisplayName { get; init; } = string.Empty;
}
