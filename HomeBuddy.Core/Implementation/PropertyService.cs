using HomeBuddy.Core.Contract;
using HomeBuddy.Core.DTO.Request;
using HomeBuddy.Core.DTO.Response;
using HomeBuddy.Core.Exceptions;
using HomeBuddy.Domain.Common;
using HomeBuddy.Domain.Entities;
using HomeBuddy.Domain.Enum;
using HomeBuddy.Domain.QueryParameters;
using HomeBuddy.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace HomeBuddy.Core.Implementation
{
    public class PropertyService : IPropertyService
    {
        private readonly IApplicationDbContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PropertyService(IApplicationDbContext dbContext, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Response<PropertyResponse>> AddPropertyAsync(SavePropertyRequest request, CancellationToken cancellationToken)
        {
            var property = new Property { LandlordId = GetLoggedInUserId() };
            CopyDetails(request, property);

            _dbContext.Properties.Add(property);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return new Response<PropertyResponse>(ToResponse(property), "Property added. It is waiting for an admin to approve it.");
        }

        public async Task<Response<PropertyResponse>> EditPropertyAsync(string id, SavePropertyRequest request, CancellationToken cancellationToken)
        {
            var landlordId = GetLoggedInUserId();
            var property = await _dbContext.Properties
                .FirstOrDefaultAsync(x => x.Id == id && x.LandlordId == landlordId, cancellationToken);

            if (property == null)
            {
                throw new ApiException("Property not found.", (int)HttpStatusCode.NotFound, HttpStatusCode.NotFound);
            }

            CopyDetails(request, property);

            property.Status = PropertyStatus.Pending;
            property.RejectionReason = null;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new Response<PropertyResponse>(ToResponse(property), "Property updated. It is waiting for an admin to approve it.");
        }

        public async Task<PagedResponse<List<PropertyResponse>>> GetPendingPropertiesAsync(UrlQueryParameters queryParameters, CancellationToken cancellationToken)
        {
            var pending = _dbContext.Properties.Where(x => x.Status == PropertyStatus.Pending);

            var totalRecords = await pending.CountAsync(cancellationToken);

            var properties = await pending
                .OrderBy(x => x.CreatedAt)
                .ThenBy(x => x.Id)
                .Skip((queryParameters.PageNumber - 1) * queryParameters.PageSize)
                .Take(queryParameters.PageSize)
                .ToListAsync(cancellationToken);

            return new PagedResponse<List<PropertyResponse>>(properties.Select(ToResponse).ToList(),
                queryParameters.PageNumber, queryParameters.PageSize, totalRecords, "Properties waiting for approval.");
        }

        public async Task<Response<PropertyResponse>> ApprovePropertyAsync(string id, CancellationToken cancellationToken)
        {
            var property = await GetPendingPropertyAsync(id, cancellationToken);

            property.Status = PropertyStatus.Approved;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new Response<PropertyResponse>(ToResponse(property), "Property approved.");
        }

        public async Task<Response<PropertyResponse>> RejectPropertyAsync(string id, RejectPropertyRequest request, CancellationToken cancellationToken)
        {
            var property = await GetPendingPropertyAsync(id, cancellationToken);

            property.Status = PropertyStatus.Rejected;
            property.RejectionReason = request.Reason;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new Response<PropertyResponse>(ToResponse(property), "Property rejected.");
        }

        // Approve and reject both start here, so neither can decide on the same property twice.
        private async Task<Property> GetPendingPropertyAsync(string id, CancellationToken cancellationToken)
        {
            var property = await _dbContext.Properties.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (property == null)
            {
                throw new ApiException("Property not found.", (int)HttpStatusCode.NotFound, HttpStatusCode.NotFound);
            }

            if (property.Status != PropertyStatus.Pending)
            {
                throw new ApiException($"This property is already {property.Status.ToString().ToLower()}.", (int)HttpStatusCode.Conflict, HttpStatusCode.Conflict);
            }

            return property;
        }

        // Reads the user id from the login token, which the user cannot change.
        private string GetLoggedInUserId()
        {
            var userId = _httpContextAccessor.HttpContext?.User.Claims.FirstOrDefault(x => x.Type == "userId")?.Value;

            return userId ?? throw new ApiException("You are not logged in.", (int)HttpStatusCode.Unauthorized, HttpStatusCode.Unauthorized);
        }

        private static void CopyDetails(SavePropertyRequest request, Property property)
        {
            property.Title = request.Title;
            property.Description = request.Description;
            property.Purpose = request.Purpose;
            property.Price = request.Price;
            property.State = request.State;
            property.City = request.City;
            property.Address = request.Address;
            property.Bedrooms = request.Bedrooms;
            property.Bathrooms = request.Bathrooms;
        }

        private static PropertyResponse ToResponse(Property property)
        {
            return new PropertyResponse
            {
                Id = property.Id,
                Title = property.Title,
                Description = property.Description,
                Purpose = property.Purpose,
                Price = property.Price,
                State = property.State,
                City = property.City,
                Address = property.Address,
                Bedrooms = property.Bedrooms,
                Bathrooms = property.Bathrooms,
                Status = property.Status,
                RejectionReason = property.RejectionReason,
                CreatedAt = property.CreatedAt,
            };
        }
    }
}
