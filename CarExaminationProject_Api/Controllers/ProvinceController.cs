using CarExaminationProject_Service.DTOs.Provinces;
using CarExaminationProject_Service.Services.Provinces;
using Microsoft.AspNetCore.Mvc;

namespace CarExaminationProject_Api.Controllers
{
    [ApiController]
    [Route("Provinces")]
    public class ProvinceController : ControllerBase
    {
        private readonly IProvinceService _provinceService;

        public ProvinceController(IProvinceService provinceService)
        {
            _provinceService = provinceService;
        }

        [HttpGet]
        public async Task<IActionResult> GetProvincesAsync()
        {
            return Ok(await _provinceService.GetAllAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProvinceDto dto)
        {
            var id = await _provinceService.CreateAsync(dto);
            return Ok(id);
        }
    }
}
