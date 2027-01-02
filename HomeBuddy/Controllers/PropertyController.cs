using HomeBuddy.Core.Contract;
using HomeBuddy.Core.DTO.Request;
using HomeBuddy.Core.DTO.Response;
using HomeBuddy.Domain.Common;
using HomeBuddy.Domain.Constant;
using HomeBuddy.Domain.QueryParameters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HomeBuddy.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class PropertyController : ControllerBase
    {
        private readonly IPropertyService _propertyService;

        public PropertyController(IPropertyService propertyService)
        {
            _propertyService = propertyService;
        }

        [Authorize(Roles = Roles.Landlord)]
        [HttpPost]
        public async Task<ActionResult<Response<PropertyResponse>>> AddProperty(SavePropertyRequest request)
        {
            return Ok(await _propertyService.AddPropertyAsync(request, HttpContext.RequestAborted));
        }

        [Authorize(Roles = Roles.Landlord)]
        [HttpPut("{id}")]
        public async Task<ActionResult<Response<PropertyResponse>>> EditProperty(string id, SavePropertyRequest request)
        {
            return Ok(await _propertyService.EditPropertyAsync(id, request, HttpContext.RequestAborted));
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpGet("pending")]
        public async Task<ActionResult<PagedResponse<List<PropertyResponse>>>> GetPendingProperties([FromQuery] UrlQueryParameters queryParameters)
        {
            return Ok(await _propertyService.GetPendingPropertiesAsync(queryParameters, HttpContext.RequestAborted));
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPost("{id}/approve")]
        public async Task<ActionResult<Response<PropertyResponse>>> ApproveProperty(string id)
        {
            return Ok(await _propertyService.ApprovePropertyAsync(id, HttpContext.RequestAborted));
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPost("{id}/reject")]
        public async Task<ActionResult<Response<PropertyResponse>>> RejectProperty(string id, RejectPropertyRequest request)
        {
            return Ok(await _propertyService.RejectPropertyAsync(id, request, HttpContext.RequestAborted));
        }
    }
}
