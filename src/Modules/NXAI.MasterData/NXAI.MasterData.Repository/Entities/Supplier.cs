using NXAI.Infra.Repository;

namespace NXAI.MasterData.Repository.Entities;

/// <summary>
/// 供应商
/// </summary>
public class Supplier : EfFullAuditEntity, ISoftDelete
{
    /// <summary>编码最大长度。</summary>
    public static readonly int Code_MaxLength = 32;
    /// <summary>名称最大长度。</summary>
    public static readonly int Name_MaxLength = 128;
    /// <summary>Contact Name最大长度。</summary>
    public static readonly int ContactName_MaxLength = 64;
    /// <summary>手机号最大长度。</summary>
    public static readonly int Mobile_MaxLength = 20;
    /// <summary>邮箱最大长度。</summary>
    public static readonly int Email_MaxLength = 64;
    /// <summary>详细地址最大长度。</summary>
    public static readonly int Address_MaxLength = 256;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 512;

    /// <summary>
    /// 供应商编码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 供应商名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 联系人
    /// </summary>
    public string ContactName { get; set; } = string.Empty;

    /// <summary>
    /// 联系电话
    /// </summary>
    public string Mobile { get; set; } = string.Empty;

    /// <summary>
    /// 邮箱
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// 地址
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// 启用状态
    /// </summary>
    public bool Status { get; set; } = true;

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = string.Empty;

    /// <summary>
    /// 软删除
    /// </summary>
    public bool IsDeleted { get; set; }
}
