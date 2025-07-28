namespace EmpTech.Camera.Utils.Pagination
{
    /// <summary>
    /// </summary>
    public class PageQueryOrder
    {
        /// <summary>
        /// 页码，从1开始
        /// </summary>
        public int PageIndex { get; set; } = 0;

        /// <summary>
        /// 页码大小
        /// </summary>
        public int PageSize { get; set; } = 10;

        /// <summary>
        /// 排序规则
        /// </summary>
        public List<Order> Orders { get; set; } = [new(Direction.Desc, "LastModifiedTime")];
    }
}
