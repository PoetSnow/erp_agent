namespace NXAI.SupplyChain.Application.Contracts.Exceptions;

/// <summary>
/// 跨模块库存操作异常（防腐层，Manufacturing/Sales 等模块可捕获）
/// </summary>
public sealed class SupplyChainInventoryException(string message) : Exception(message);
