using CarExaminationProject_Domain.Entities;
using CarExaminationProject_Repositories.Repositories.Generics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Repositories.Repositories.Appointments
{
    public interface IAppointmentRepository : IGenericRepository<Appointment>
    {
        Task<int> CountByScheduleAsync(int scheduleId);
        Task<bool> UserHasActiveAppointmentAsync(int userId, int scheduleId);
    }

}
