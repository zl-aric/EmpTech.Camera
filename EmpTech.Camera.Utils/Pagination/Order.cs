namespace EmpTech.Camera.Utils.Pagination
{
    /// <summary>
    /// </summary>
    /// <remarks></remarks>
    /// <param name="direction"></param>
    /// <param name="property"></param>
    public class Order(Direction direction, string property)
    {
        /// <summary>
        /// </summary>
        public Direction Direction
        {
            get; set;
        } = direction;

        /// <summary>
        /// </summary>
        public string Property
        {
            get; set;
        } = property;
    }
}
