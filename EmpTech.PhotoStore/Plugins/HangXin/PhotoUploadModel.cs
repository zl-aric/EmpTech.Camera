using Newtonsoft.Json;

namespace EmpTech.PhotoStore.Plugins.HangXin
{
    public class PhotoUploadModel
    {
        /// <summary>
        /// 相片编号
        /// </summary>
        [JsonProperty("xpbh")]
        public string BusinessNo { get; set; }

        /// <summary>
        /// 照片的BASE64编码内容
        /// </summary>
        [JsonProperty("xpnr")]
        public string Content { get; set; }

        /// <summary>
        /// 系统名称
        /// </summary>
        [JsonProperty("xtmc")]
        public string SysName { get; set; }

        /// <summary>
        /// 母片BASE64编码内容
        /// </summary>
        [JsonProperty("xpall")]
        public string OriginalContent { get; set; }

        /// <summary>
        /// 是否人工强制通过
        /// </summary>
        [JsonIgnore]
        public bool MandatoryPassed { get; set; }

        /// <summary>
        /// 是否人工强制通过 0:否 1：是
        /// </summary>
        [JsonProperty("sfrgqztg")]
        public string MandatoryPassedStr
        {
            get
            {
                return MandatoryPassed ? "1" : "0";
            }
        }

        /// <summary>
        /// 拍照时间
        /// </summary>
        [JsonIgnore]
        public DateTime TakeDate { get; set; } = DateTime.Now;

        /// <summary>
        /// 拍照时间 格式yyyyMMddHHmmss
        /// </summary>
        [JsonProperty("psrq")]
        public string TakeDateStr
        {
            get
            {
                return TakeDate.ToString("yyyyMMddHHmmss");
            }
        }
    }
}