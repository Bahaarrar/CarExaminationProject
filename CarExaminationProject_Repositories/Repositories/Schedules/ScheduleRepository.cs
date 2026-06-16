using CarExaminationProject_Domain.Entities;
using CarExaminationProject_Repositories.Migrations;
using CarExaminationProject_Repositories.Repositories.Generics;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Repositories.Repositories.Schedules
{
    public class ScheduleRepository: GenericRepository<Schedule>, IScheduleRepository
    {
        public ScheduleRepository(AppDbContext context) : base(context) 
        {

        }

        public async Task<Schedule?> GetActiveScheduleAsync(int centerId, DateTime date)
        {
            return await _dbSet.FirstOrDefaultAsync(x =>x.InspectionCenterId == centerId &&x.Date.Date == date.Date && x.IsActive);
        }
        public async Task<List<Schedule>> GetByCenterIdAsync(int centerId)
        {
            return await _context.Schedules.Where(s => s.InspectionCenterId == centerId)
                .Include(s => s.InspectionCenter)
                .ToListAsync();
        }
    }
}
