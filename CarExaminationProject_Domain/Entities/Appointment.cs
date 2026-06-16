using CarExaminationProject_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Domain.Entities
{
    public class Appointment : BaseEntity
    {
       
        public bool IsDone { get; set; }
        public User User { get; set; }
        public int UserId { get; set; }
        public int CarId { get; set; }
        public Car Car { get; set; }

        public int InspectionCenterId { get; set; }
        public InspectionCenter InspectionCenter { get; set; }
        public int ScheduleId { get; set; }
        public Schedule Schedule { get; set; }

        public DateTime AppointmentDate { get; set; }
        public AppointmentStatus Status { get; set; }

        public InspectionRecord? InspectionRecord { get; set; }

    }
}
