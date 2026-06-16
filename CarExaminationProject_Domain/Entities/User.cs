using CarExaminationProject_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Domain.Entities
{
    public class User : BaseEntity
    {
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public UserRole Role { get; set; } = UserRole.Costumer;
        public int CityId { get; set; }
        public City City { get; set; }
        public List<Car> Cars { get; set; } = new List<Car>();
        public List<Appointment> Appointments { get; set; } = new List<Appointment>();

    }
}
