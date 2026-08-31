namespace NXAI.Devices.Domain.Aggregates
{
    /// <summary>
    /// 面部特征
    /// </summary>
    public class FaceFeature
    {
        public long FaceId { get; set; }

        public string Code { get; set; }

        public string Category { get; set; }

        public string feature_group { get; set; }


        public string name { get; set; }

        public string status { get; set; }

        public string description { get; set; }

        public string related_organs_json { get; set; }

        public string source_algorithm { get; set; }

        public string source_field { get; set; }

        public int sort_order { get; set; }


    }
}
