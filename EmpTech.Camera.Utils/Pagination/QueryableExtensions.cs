using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Reflection;

namespace EmpTech.Camera.Utils.Pagination
{
    /// <summary>
    /// </summary>
    public static class QueryableExtensions
    {
        /// <summary>
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="query"></param>
        /// <param name="pageQuery"></param>
        /// <returns></returns>
        public static IQueryable<TEntity> OrderBy<TEntity>(this IQueryable<TEntity> query, PageQueryOrder pageQuery) where TEntity : new()
        {
            if (!query.Any() || pageQuery == null || pageQuery.Orders == null || pageQuery.Orders.Count == 0)
            {
                return query;
            }

            PropertyInfo[] properties = typeof(TEntity).GetProperties(BindingFlags.Instance | BindingFlags.Public);
            int index = 0;
            foreach (Order order in pageQuery.Orders)
            {
                if (order != null && order.Property != null)
                {
                    PropertyInfo propertyInfo = properties.FirstOrDefault((PropertyInfo pi) => pi.Name.Equals(order.Property, StringComparison.InvariantCultureIgnoreCase));
                    if (propertyInfo != null)
                    {
                        Expression<Func<TEntity, object>> expression = GetExpression<TEntity, object>(propertyInfo);
                        if (index == 0)
                        {
                            if (order.Direction == Direction.Desc)
                                query = query.OrderByDescending(expression);
                            else
                                query = query.OrderBy(expression);
                        }
                        else
                        {
                            if (order.Direction == Direction.Desc)
                                query = ((IOrderedQueryable<TEntity>)query).ThenByDescending(expression);
                            else
                                query = ((IOrderedQueryable<TEntity>)query).ThenBy(expression);
                        }
                    }
                    index++;
                }
            }

            return query;
        }

        private static Expression<Func<TEntity, TKey>> GetExpression<TEntity, TKey>(PropertyInfo propertyInfo)
        {
            ParameterExpression parameterExpression = Expression.Parameter(typeof(TEntity), "x");
            return Expression.Lambda<Func<TEntity, TKey>>(Expression.Convert(Expression.Property(parameterExpression, propertyInfo), typeof(object)),
            [
                parameterExpression
            ]);
        }

        /// <summary>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query"></param>
        /// <param name="pageQuery"></param>
        /// <returns></returns>
        public static async Task<Page<T>> GetPageAsync<T>(this IQueryable<T> query, PageQueryOrder pageQuery) where T : new()
        {
            Page<T> result = new()
            {
                PageSize = pageQuery.PageSize,
                PageIndex = pageQuery.PageIndex
            };
            var pageInedx = pageQuery.PageIndex - 1;
            if (pageInedx < 0)
                pageInedx = 0;

            if (!query.Any())
            {
                result.Data = null;
                result.TotalPages = 0;
                result.TotalCount = 0;
                return result;
            }

            result.TotalCount = query.Count();
            result.TotalPages = result.TotalCount / pageQuery.PageSize + (result.TotalCount % pageQuery.PageSize > 0 ? 1 : 0);
            query = query.OrderBy(pageQuery).Skip(pageInedx * pageQuery.PageSize).Take(pageQuery.PageSize);

            result.Data = await query.ToListAsync();

            return result;
        }

        /// <summary>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query"></param>
        /// <param name="pageQuery"></param>
        /// <returns></returns>
        public static Page<T> GetPage<T>(this IEnumerable<T> query, PageQueryOrder pageQuery) where T : new()
        {
            Page<T> result = new()
            {
                PageSize = pageQuery.PageSize,
                PageIndex = pageQuery.PageIndex
            };
            var pageInedx = pageQuery.PageIndex - 1;
            if (pageInedx < 0)
                pageInedx = 0;

            if (!query.Any())
            {
                result.Data = null;
                result.TotalPages = 0;
                result.TotalCount = 0;
                return result;
            }

            result.TotalCount = query.Count();
            result.TotalPages = result.TotalCount / pageQuery.PageSize + (result.TotalCount % pageQuery.PageSize > 0 ? 1 : 0);
            query = query.OrderBy(pageQuery).Skip(pageInedx * pageQuery.PageSize).Take(pageQuery.PageSize);

            result.Data = query.ToList();

            return result;
        }

        /// <summary>
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="query"></param>
        /// <param name="pageQuery"></param>
        /// <returns></returns>
        public static IEnumerable<TEntity> OrderBy<TEntity>(this IEnumerable<TEntity> query, PageQueryOrder pageQuery) where TEntity : new()
        {
            if (!query.Any() || pageQuery == null || pageQuery.Orders == null || pageQuery.Orders.Count == 0)
            {
                return query;
            }

            PropertyInfo[] properties = typeof(TEntity).GetProperties(BindingFlags.Instance | BindingFlags.Public);
            int index = 0;
            foreach (Order order in pageQuery.Orders)
            {
                if (order != null && order.Property != null)
                {
                    PropertyInfo? propertyInfo = properties.FirstOrDefault((PropertyInfo pi) => pi.Name.Equals(order.Property, StringComparison.InvariantCultureIgnoreCase));
                    if (propertyInfo != null)
                    {
                        object func(TEntity enity) => propertyInfo;
                        if (index == 0)
                        {
                            if (order.Direction == Direction.Desc)
                                query = query.OrderByDescending(func);
                            else
                                query = query.OrderBy(func);
                        }
                        else
                        {
                            if (order.Direction == Direction.Desc)
                                query = ((IOrderedEnumerable<TEntity>)query).ThenByDescending(func);
                            else
                                query = ((IOrderedEnumerable<TEntity>)query).ThenBy(func);
                        }
                    }
                    index++;
                }
            }

            return query;
        }
    }
}
