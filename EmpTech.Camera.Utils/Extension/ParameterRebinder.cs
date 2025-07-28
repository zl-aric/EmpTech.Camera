using System.Linq.Expressions;

namespace EmpTech.Camera.Utils.Extension
{
    /// <summary>
    /// ParameterRebinder
    /// </summary>
    /// <remarks>
    /// <see cref="ParameterRebinder"/>
    /// </remarks>
    /// <param name="map"></param>
    public class ParameterRebinder(Dictionary<ParameterExpression, ParameterExpression> map) : ExpressionVisitor
    {
        private readonly Dictionary<ParameterExpression, ParameterExpression> map = map ?? [];

        /// <summary>
        /// ReplaceParameters
        /// </summary>
        /// <param name="map"></param>
        /// <param name="exp"></param>
        /// <returns></returns>
        public static Expression ReplaceParameters(Dictionary<ParameterExpression, ParameterExpression> map, Expression exp) => new ParameterRebinder(map).Visit(exp);

        /// <summary>
        /// VisitParameter
        /// </summary>
        /// <param name="node"></param>
        /// <returns></returns>
        protected override Expression VisitParameter(ParameterExpression node)
        {
            if (map.TryGetValue(node, out var replacement))
            {
                node = replacement;
            }

            return base.VisitParameter(node);
        }
    }
}
