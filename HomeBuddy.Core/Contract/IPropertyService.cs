using HomeBuddy.Core.DTO.Request;
using HomeBuddy.Core.DTO.Response;
using HomeBuddy.Domain.Common;
using HomeBuddy.Domain.QueryParameters;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HomeBuddy.Core.Contract
{
    public interface IPropertyService
    {
        Task<Response<PropertyResponse>> AddPropertyAsync(SavePropertyRequest request, CancellationToken cancellationToken);
        Task<Response<PropertyResponse>> EditPropertyAsync(string id, SavePropertyRequest request, CancellationToken cancellationToken);
        Task<PagedResponse<List<PropertyResponse>>> GetPendingPropertiesAsync(UrlQueryParameters queryParameters, CancellationToken cancellationToken);
        Task<Response<PropertyResponse>> ApprovePropertyAsync(string id, CancellationToken cancellationToken);
        Task<Response<PropertyResponse>> RejectPropertyAsync(string id, RejectPropertyRequest request, CancellationToken cancellationToken);
    }
}
