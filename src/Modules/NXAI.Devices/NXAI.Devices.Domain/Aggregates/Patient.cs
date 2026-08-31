using NXAI.Infra.Repository;

namespace NXAI.Devices.Domain.Aggregates
{
    public class Patient : EfFullAuditEntity
    {
        /// <summary>
        /// 就诊人姓名
        /// </summary>
        public string PatientName { get; set; } = string.Empty;

        /// <summary>
        /// 性别
        /// </summary>
        public string Gender { get; set; } = string.Empty;

        /// <summary>
        /// 年龄
        /// </summary>
        public int? Age { get; set; }

        /// <summary>
        /// 设备id
        /// </summary>
        public long DeviceId { get; set; }
    }
}
