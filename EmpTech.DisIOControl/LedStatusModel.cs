namespace EmpTech.DisIOControl
{
    public class LedStatusModel
    {
        /// <summary>
        /// LED灯的索引
        /// </summary>
        public int Index { get; set; }

        /// <summary>
        /// 亮度
        /// </summary>
        public int Brightness { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public LedStatusType Status { get; set; }
    }
}
