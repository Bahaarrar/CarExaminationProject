using CarExaminationProject_Repositories.Repositories.Schedules;
using CarExaminationProject_Service.DTOs.Schedules;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Service.Services.Schedules
{
    public class ScheduleService : IScheduleService
    {
        private readonly IScheduleRepository _scheduleRepository;

        public ScheduleService(IScheduleRepository scheduleRepository)
        {
            _scheduleRepository = scheduleRepository;
        }

        public async Task<List<ScheduleDto>> GetAvailableSchedulesByCenterAsync(int centerId)
        {
            if (centerId <= 0)
            {

                throw new ArgumentException("centerId is invalid");
            }

            var schedules = await _scheduleRepository.GetAllQueryable(s =>
            
                    s.InspectionCenterId == centerId &&
                    s.IsActive &&
                    s.BookedCount < s.Capacity).Include(s => s.InspectionCenter).ToListAsync();
            
           
            if (!schedules.Any())
            {

                return new List<ScheduleDto>();
            }

            return schedules.Select(s => new ScheduleDto
            {
                Id = s.Id,
                Date = s.Date,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                InspectionCenterName = s.InspectionCenter.Name
            }).ToList();
        }
    }
}
