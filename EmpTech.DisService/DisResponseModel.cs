using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.DisService
{
    public class DisResponseModel
    {
        /// <summary>
        ///  消息唯一标识符，必填。
        /// </summary>
        [JsonProperty("seq")]
        public string Seq { get; set; }

        /// <summary>
        /// 需要执行的指令类别，必填
        /// </summary>
        [JsonProperty("cmd")]
        public string Cmd { get; set; }

        [JsonProperty("code")] public string Code { get; set; }

        [JsonProperty("msg")] public string Message { get; set; }

        /// <summary>
        /// 下发指令的日期时间，YYYYMMDDhhmmss，bcd 字符串格式；
        /// </summary>
        [JsonProperty("datetime")]
        public string Datetime { get; set; }

        /// <summary>
        /// 必填，多个同款设备的工位号；"00"~"99" 个，默认从"00"开始
        /// </summary>
        [JsonProperty("posidx")]
        public string Posidx { get; set; }

        /// <summary>
        /// 请求指令的超时时间，必填，单位毫秒；
        /// </summary>
        [JsonProperty("Timeout")]
        public string Timeout { get; set; }

        [JsonProperty("data")] private object? _data { get; set; }

        [JsonIgnore]
        public JObject? Data
        {
            get
            {
                return _data switch
                {
                    JObject obj => obj,
                    string s when string.IsNullOrWhiteSpace(s) => null,
                    _ => null
                };
            }
            set => _data = value;
        }


        /// <summary>
        /// 1031 代表trace消息，
        /// </summary>
        public bool IsFinished => !string.IsNullOrEmpty(this.Code) && this.Code != DisResponseCode.Processing;

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess => !string.IsNullOrEmpty(this.Code) && this.Code == DisResponseCode.Success;

        /// <summary>
        /// 验证响应模型的必填字段
        /// </summary>
        /// <returns>验证是否通过</returns>
        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Seq) &&
                   !string.IsNullOrWhiteSpace(Cmd) &&
                   !string.IsNullOrWhiteSpace(Code);
        }
    }
}