namespace NXAI.Devices.Domain.Aggregates
{
    /// <summary>
    /// 面诊体质
    /// </summary>
    public class FaceConstitution
    {
        /// <summary>
        /// 面诊id
        /// </summary>
        public long FaceId { get; set; }

        /// <summary>
        /// 编码
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 等级
        /// </summary>
        public string Level { get; set; } = string.Empty;

        /// <summary>
        /// 评分
        /// </summary>
        public decimal Score { get; set; }

        /// <summary>
        /// 特征
        /// </summary>
        public string Features { get; set; } = string.Empty;

        /// <summary>
        /// 常见病
        /// </summary>
        public string CommonDiseases { get; set; } = string.Empty;

        /// <summary>
        /// 调节
        /// </summary>
        public string Conditioning { get; set; } = string.Empty;

        /// <summary>
        /// 排序
        /// </summary>
        public int SortOrder { get; set; }
    }
}

