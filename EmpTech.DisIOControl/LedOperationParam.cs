namespace EmpTech.DisIOControl
{
    internal class LedOperationParam : LedBrightnessParam
    {
        public string Status { get; set; }

        public string BlinkTime { get; set; }

        public string BlinkTimes { get; set; }
    }
}