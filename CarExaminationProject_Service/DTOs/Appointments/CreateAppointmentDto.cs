using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Service.DTOs.Appointments
{
    public class CreateAppointmentDto
    {
        public int CarId { get; set; }
        public int ScheduleId { get; set; }
    }
}
