using NXAI.MasterData.Application.Contracts.Enums;

namespace NXAI.MasterData.Application.Contracts.Dtos;

/// <summary>
/// 物料分类创建参数
/// </summary>
public class MaterialCategoryCreationDto : InputDto
{
    /// <summary>父级 Id</summary>
    public long ParentId { get; set; }
    /// <summary>编码</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>名称</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>层级</summary>
    public int Level { get; set; }
    /// <summary>物料类型</summary>
    public MaterialType? MaterialType { get; set; }
    /// <summary>排序号</summary>
    public int Ordinal { get; set; }
    /// <summary>启用状态</summary>
    public bool Status { get; set; } = true;
}

/// <summary>
/// 物料分类更新参数
/// </summary>
public class MaterialCategoryUpdationDto : MaterialCategoryCreationDto;

[Serializable]
/// <summary>
/// 物料分类详情
/// </summary>
public class MaterialCategoryDto : MaterialCategoryCreationDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
}
