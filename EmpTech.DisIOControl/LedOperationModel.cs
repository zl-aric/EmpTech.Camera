namespace EmpTech.DisIOControl
{
    public class LedOperationModel
    {
        public LedOperationModel()
        {
            Brightness = 500;
        }

        /// <summary>
        /// LED灯的索引
        /// </summary>
        public int Index { get; set; }

        /// <summary>
        /// 亮度
        /// </summary>
        public int Brightness { get; set; }
    }
}