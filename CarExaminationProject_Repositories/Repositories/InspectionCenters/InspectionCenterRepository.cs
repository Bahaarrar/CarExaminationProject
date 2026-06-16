using CarExaminationProject_Domain.Entities;
using CarExaminationProject_Repositories.Migrations;
using CarExaminationProject_Repositories.Repositories.Generics;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Repositories.Repositories.InspectionCenters
{
    public class InspectionCenterRepository: GenericRepository<InspectionCenter>, IInspectionCenterRepository
    {
        public InspectionCenterRepository(AppDbContext context) : base(context)
        {
        
        }

        public async Task<List<InspectionCenter>> GetByCityIdAsync(int cityId)
        {
            return await _dbSet.Where(x => x.CityId == cityId).ToListAsync();
        }
    }
}
