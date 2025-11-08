namespace EmpTech.ManualCheck.ChengDu
{
    public class UploadParameters
    {
        public string FileName { get; set; } = @"";
        public string Sfzhm { get; set; } = "";
        public string FileBaseInfo { get; set; } = "";
        
        public static string PeopleType => "R";
        public static int UseType => 2;
        public static string PayId => "";
        public static string Phone => "";
        public static string OptionInfo => "CHINA";
        public static int JustSendToServer => 0;
    }
}