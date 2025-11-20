namespace EmpTech.ManualCheck.ChengDu
{
    public class UploadParameters
    {
        public string FileName { get; set; } = @"";
        public string Sfzhm { get; set; } = "";
        public string FileBaseInfo { get; set; } = "";

        /// <summary>
        /// 照片类型
        /// 0：身份证
        /// 1：港澳证（蓝底）
        /// 2：港澳证（白底）
        /// 3：港澳证（灰底）
        /// 4：驾驶证
        /// </summary>
        public int UseType { get; set; } = 2;

        public static string PeopleType => "R";

        public static string PayId => "";
        public static string Phone => "";
        public static string OptionInfo => "CHINA";
        public static int JustSendToServer => 0;
    }
}