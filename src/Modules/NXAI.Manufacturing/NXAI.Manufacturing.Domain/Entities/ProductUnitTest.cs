using NXAI.Infra.Repository;

namespace NXAI.Manufacturing.Domain.Entities;

/// <summary>
/// Unit 测试记录
/// </summary>
public class ProductUnitTest : EfBasicAuditEntity
{
    /// <summary>失败原因最大长度。</summary>
    public static readonly int FailReason_MaxLength = 512;

    /// <summary>生产 Unit Id。</summary>
    public long ProductUnitId { get; set; }
    /// <summary>Test Round。</summary>
    public int TestRound { get; set; }
    /// <summary>是否通过。</summary>
    public bool Passed { get; set; }
    /// <summary>失败原因。</summary>
    public string FailReason { get; set; } = string.Empty;
    /// <summary>Tested时间。</summary>
    public DateTime TestedTime { get; set; }
}
