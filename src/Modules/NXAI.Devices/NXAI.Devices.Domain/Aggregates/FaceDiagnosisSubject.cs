using NXAI.Infra.Repository;

namespace NXAI.Devices.Domain.Aggregates;

/// <summary>面诊题目（dx_face_diagnosis_subject）。</summary>
public class FaceDiagnosisSubject : EfEntity
{
    /// <summary>
    /// 面诊id
    /// </summary>
    public long FaceId { get; set; } 

    /// <summary>
    /// 排序
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// 题目id
    /// </summary>
    public string SubjectId { get; set; } = string.Empty;

    /// <summary>
    /// 题目标题
    /// </summary>
    public string SubjectTitle { get; set; } = string.Empty;

    /// <summary>
    /// 题目类型 0=填空 1=选择
    /// </summary>
    public int SubjectType { get; set; } = 1;
  
    /// <summary>
    /// 答案
    /// </summary>
    public string AnswerText { get; set; } = string.Empty;

    /// <summary>
    /// 
    /// </summary>
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
    public DateTime ModifyTime { get; set; } = DateTime.UtcNow;
}
