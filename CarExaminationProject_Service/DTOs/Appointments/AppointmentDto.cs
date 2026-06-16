using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Service.DTOs.Appointments
{
    public class AppointmentDto
    {
        public int Id { get; set; }
        public string CarPlate { get; set; }
        public string InspectionCenterName { get; set; }
        public DateTime Date { get; set; }
    }
}
