namespace NXAI.Manufacturing.Domain.Rules;

/// <summary>
/// 生产退料纯函数规则（零 I/O）。
/// </summary>
public static class MaterialReturnRules
{
    /// <summary>
    /// 序列号管理物料：SN 条数必须与退料数量一致。
    /// </summary>
    /// <param name="serialNos">录入的序列号列表。</param>
    /// <param name="qty">退料数量。</param>
    /// <exception cref="Exceptions.MaterialReturnDomainException">数量不一致时抛出。</exception>
    public static void EnsureSerialQtyMatches(IReadOnlyList<string> serialNos, decimal qty)
    {
        if (serialNos.Count != (int)qty)
        {
            throw new Exceptions.MaterialReturnDomainException("序列号数量必须与退料数量一致");
        }
    }
}
