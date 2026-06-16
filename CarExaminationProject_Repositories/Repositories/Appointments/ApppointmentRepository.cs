using CarExaminationProject_Domain.Entities;
using CarExaminationProject_Repositories.Migrations;
using CarExaminationProject_Repositories.Repositories.Generics;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Repositories.Repositories.Appointments
{
    public class AppointmentRepository: GenericRepository<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(AppDbContext context) : base(context) { }

        public async Task<int> CountByScheduleAsync(int scheduleId)
        {
            return await _dbSet.CountAsync(x => x.ScheduleId == scheduleId);
        }

        public async Task<bool> UserHasActiveAppointmentAsync(int userId, int scheduleId)
        {
            return await _dbSet.AnyAsync(x =>x.UserId == userId && x.ScheduleId == scheduleId);
        }
    }
}
