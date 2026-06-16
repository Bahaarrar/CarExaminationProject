using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Domain.Entities
{

    public class InspectionCenter : BaseEntity
    {
        public string Name { get; set; }
        public string Address { get; set; }

        public int CityId { get; set; }
        public City City { get; set; }

        public List<Schedule> Schedules { get; set; } = new List<Schedule>();
        public List<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
