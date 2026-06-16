using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Service.DTOs.Schedules
{
    public class ScheduleDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }

        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public string InspectionCenterName { get; set; } 
    }
}
