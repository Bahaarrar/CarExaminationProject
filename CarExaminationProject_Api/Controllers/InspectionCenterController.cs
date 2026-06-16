using CarExaminationProject_Service.Services.InspectionCenters;
using Microsoft.AspNetCore.Mvc;

namespace CarExaminationProject_Api.Controllers
{
    [ApiController]
    [Route("InspectionCenters")]
    public class InspectionCenterController : ControllerBase
    {
        private readonly IInspectionCenterService _inspectionCenterenterService;

        public InspectionCenterController(IInspectionCenterService inspectionCenterenterService)
        {
            _inspectionCenterenterService = inspectionCenterenterService;
        }

        [HttpGet("city/{cityId:int}")]
        public async Task<IActionResult> GetCentersByCityAsync(int cityId)
        {
            return Ok(await _inspectionCenterenterService.GetByCityIdAsync(cityId));
        }
    }
}
