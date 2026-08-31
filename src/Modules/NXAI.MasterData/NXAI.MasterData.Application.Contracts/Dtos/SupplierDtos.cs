namespace NXAI.MasterData.Application.Contracts.Dtos;

/// <summary>
/// 供应商创建参数
/// </summary>
public class SupplierCreationDto : InputDto
{
    /// <summary>编码</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>名称</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>联系人</summary>
    public string ContactName { get; set; } = string.Empty;
    /// <summary>手机号</summary>
    public string Mobile { get; set; } = string.Empty;
    /// <summary>邮箱</summary>
    public string Email { get; set; } = string.Empty;
    /// <summary>地址</summary>
    public string Address { get; set; } = string.Empty;
    /// <summary>启用状态</summary>
    public bool Status { get; set; } = true;
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 供应商更新参数
/// </summary>
public class SupplierUpdationDto : SupplierCreationDto;

[Serializable]
/// <summary>
/// 供应商详情
/// </summary>
public class SupplierDto : SupplierCreationDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
}
