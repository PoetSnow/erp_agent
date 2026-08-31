namespace NXAI.Devices.Domain.Aggregates
{
    /// <summary>
    /// 调理建议
    /// </summary>
    public class FaceAdvice
    {
        /// <summary>
        /// 舌诊主id
        /// </summary>
        public long FaceId { get; set; }

        /// <summary>
        /// 枚举 diet|exercise|sleep|emotion|medicine|acupoint|musicTherapy|moxibustion|other
        /// </summary>
        public string Bucket { get; set; } = string.Empty;

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; } = string.Empty;

        public string Kind { get; set; } = string.Empty;

        public int Sort { get; set; }
    }
}
