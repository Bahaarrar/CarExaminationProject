using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Domain.Entities
{
    public class Car : BaseEntity
    {
        public string ShasiNumber { get; set; }
        public string PlateNumber { get; set; }
        public string Model { get; set; }
        public string Brand { get; set; }
        public int ManufactureYear { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }
        public List<Appointment> Appointments { get; set; } = new List<Appointment>();
        public List<InspectionRecord> InspectionRecords { get; set; } = new List<InspectionRecord>();
    }
}
