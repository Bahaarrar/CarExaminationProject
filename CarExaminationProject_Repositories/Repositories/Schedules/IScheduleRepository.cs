using CarExaminationProject_Domain.Entities;
using CarExaminationProject_Repositories.Repositories.Generics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Repositories.Repositories.Schedules
{
    public interface IScheduleRepository : IGenericRepository<Schedule>
    {
        Task<Schedule?> GetActiveScheduleAsync(int centerId, DateTime date);
        Task<List<Schedule>> GetByCenterIdAsync(int centerId);

    }
}
