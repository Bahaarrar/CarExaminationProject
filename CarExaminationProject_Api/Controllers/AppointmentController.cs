using CarExaminationProject_Service.DTOs.Appointments;
using CarExaminationProject_Service.Services.Appointments;
using Microsoft.AspNetCore.Mvc;

namespace CarExaminationProject_Api.Controllers
{
    [ApiController]
    [Route("Appointments")]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(CreateAppointmentDto dto)
        {
            int userId = 1;

            var result = await _appointmentService.CreateAsync(dto, userId);

            return Ok(result);
        }

        [HttpGet("user")]
        public async Task<IActionResult> GetUserAppointmentsAsync()
        {
            int userId = 1;

            return Ok(await _appointmentService.GetUserAppointments(userId));
        }
    }
}
