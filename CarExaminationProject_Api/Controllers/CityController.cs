using CarExaminationProject_Service.Services.Cities;
using Microsoft.AspNetCore.Mvc;

namespace CarExaminationProject_Api.Controllers
{
    [ApiController]
    [Route("Cities")]
    public class CityController : ControllerBase
    {
        private readonly ICityService _cityService;

        public CityController(ICityService cityService)
        {
            _cityService = cityService;
        }

        [HttpGet("{provinceId:int}")]
        public async Task<IActionResult> GetCitiesByProvinceAsync(int provinceId)
        {
            return Ok(await _cityService.GetByProvinceIdAsync(provinceId));
        }
    }
}
