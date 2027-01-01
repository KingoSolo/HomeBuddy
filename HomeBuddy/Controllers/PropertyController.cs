using HomeBuddy.Core.Contract;
using HomeBuddy.Core.DTO.Request;
using HomeBuddy.Core.DTO.Response;
using HomeBuddy.Domain.Common;
using HomeBuddy.Domain.Constant;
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
    }
}
