using HomeBuddy.Core.Contract;
using HomeBuddy.Core.DTO.Request;
using HomeBuddy.Core.DTO.Response;
using HomeBuddy.Core.Exceptions;
using HomeBuddy.Domain.Common;
using HomeBuddy.Domain.Entities;
using HomeBuddy.Domain.Enum;
using HomeBuddy.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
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

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new Response<PropertyResponse>(ToResponse(property), "Property updated. It is waiting for an admin to approve it.");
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
                CreatedAt = property.CreatedAt,
            };
        }
    }
}
