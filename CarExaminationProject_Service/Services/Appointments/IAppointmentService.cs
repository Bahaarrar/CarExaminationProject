using CarExaminationProject_Service.DTOs.Appointments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Service.Services.Appointments
{
    public interface IAppointmentService
    {
        Task<int> CreateAsync(CreateAppointmentDto dto, int userId);
        Task<List<AppointmentDto>> GetUserAppointments(int userId);
    }
}
