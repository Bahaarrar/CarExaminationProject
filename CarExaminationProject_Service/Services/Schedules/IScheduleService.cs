using CarExaminationProject_Service.DTOs.Schedules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Service.Services.Schedules
{
    public interface IScheduleService
    {
        Task<List<ScheduleDto>> GetAvailableSchedulesByCenterAsync(int centerId);
    }
}
