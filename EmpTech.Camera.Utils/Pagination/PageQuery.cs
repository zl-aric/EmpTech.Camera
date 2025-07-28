namespace EmpTech.Camera.Utils.Pagination
{
    /// <summary>
    /// </summary>
    /// <typeparam name="TParameter"></typeparam>
    public class PageQuery<TParameter> : PageQueryOrder
    {
        /// <summary>
        /// </summary>
        public TParameter? Parameter { get; set; }
    }
}
