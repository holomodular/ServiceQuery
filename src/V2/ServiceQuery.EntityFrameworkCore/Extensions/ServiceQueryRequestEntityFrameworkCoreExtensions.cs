using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceQuery
{
    /// <summary>
    /// Extensions for the ServiceQueryRequest object.
    /// </summary>
    public static class ServiceQueryRequestEntityFrameworkCoreExtensions
    {
        /// <summary>
        /// Execute a Service Query and return a response.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="serviceQueryRequest"></param>
        /// <param name="queryable"></param>
        /// <param name="serviceQueryOptions"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public static async Task<ServiceQueryResponse<T>> ExecuteAsync<T>(this IServiceQueryRequest serviceQueryRequest, IQueryable<T> queryable, ServiceQueryOptions serviceQueryOptions = null, CancellationToken cancellationToken = default)
            where T : class
        {
            var serviceQuery = serviceQueryRequest.GetServiceQuery();
            return await serviceQuery.ExecuteAsync<T>(queryable, serviceQueryOptions, cancellationToken);
        }
    }
}