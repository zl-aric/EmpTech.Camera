namespace EmpTech.DisIOControl
{
    public class LedBLinkModel : LedOperationModel
    {
        /// <summary>
        /// 闪烁时间
        /// </summary>
        public int BlinkTime { get; set; }

        /// <summary>
        /// 闪烁次数
        /// </summary>
        public int BlinkTimes { get; set; }
    }
}