using CarExaminationProject_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Domain.Entities
{

    public class InspectionRecord : BaseEntity
    {
        public int CarId { get; set; }
        public Car Car { get; set; }
        public Appointment Appointment { get; set; }
        public int AppointmentId { get; set; }


        public int InspectionCenterId { get; set; }
        public InspectionCenter InspectionCenter { get; set; }

        public DateTime InspectionDate { get; set; }
        public InspectionResultStatus Result { get; set; }

        public string? Notes { get; set; }
    }
}
