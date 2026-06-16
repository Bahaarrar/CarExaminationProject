using CarExaminationProject_Service.Services.Schedules;
using Microsoft.AspNetCore.Mvc;

namespace CarExaminationProject_Api.Controllers
{
    [ApiController]
    [Route("Schedules")]
    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleService _scheduleService;

        public ScheduleController(IScheduleService scheduleService)
        {
            _scheduleService = scheduleService;
        }

        [HttpGet("{centerId:int}")]
        public async Task<IActionResult> GetSchedulesByCenterAsync(int centerId)
        {
            return Ok(await _scheduleService.GetAvailableSchedulesByCenterAsync(centerId));
        }
    }
}
