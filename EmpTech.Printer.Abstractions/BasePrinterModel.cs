namespace EmpTech.Printer.Abstractions
{
    /// <summary>
    /// 所有ECL打印的基础模型
    /// </summary>
    public abstract class ECLPrinterModel
    {
        /// <summary>
        /// ecl模板路径
        /// </summary>
        public virtual string CfgName { get; set; }
    }
}
