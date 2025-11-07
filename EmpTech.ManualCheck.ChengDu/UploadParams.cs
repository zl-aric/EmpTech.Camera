namespace EmpTech.ManualCheck.ChengDu
{
    public class UploadParameters
    {
        public string PeopleType { get; set; } = "R";
        public int UseType { get; set; } = 0;
        public string FileName { get; set; } = @"";
        public string PayId { get; set; } = "";
        public string Sfzhm { get; set; } = "";
        public string Phone { get; set; } = "";
        public string OptionInfo { get; set; } = "";
        public int JustSendToServer { get; set; } = 0;
        public string FileBaseInfo { get; set; } = "";
    }


    public class QueryParameters
    {
        public string FILE_ID { get; set; } = "";
    }

}
