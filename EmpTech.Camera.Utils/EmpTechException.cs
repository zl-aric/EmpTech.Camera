namespace EmpTech.Camera.Utils
{
    /// <summary>
    /// </summary>
    /// <remarks></remarks>
    /// <param name="detail"></param>
    /// <param name="extensions"></param>
    /// <param name="type"></param>
    /// <param name="title"></param>
    /// <param name="instance"></param>
    /// <param name="status"></param>
    public class EmpTechException(string detail, IDictionary<string, string[]>? extensions = null, string type = "", string title = "", string instance = "", int status = 500) : Exception(detail)
    {
        /// <summary>
        /// </summary>
        public string Type { get; set; } = type;

        /// <summary>
        /// </summary>
        public string Title { get; set; } = title;

        /// <summary>
        /// </summary>
        public int? Status { get; set; } = status;

        /// <summary>
        /// </summary>
        public string Detail { get; set; } = detail;

        /// <summary>
        /// </summary>
        public string Instance { get; set; } = instance;

        /// <summary>
        /// </summary>
        public IDictionary<string, string[]>? Extensions { get; set; } = extensions;
    }
}
