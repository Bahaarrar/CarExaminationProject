using CarExaminationProject_Domain.Entities;
using CarExaminationProject_Domain.Enums;
using CarExaminationProject_Repositories.Migrations;
using CarExaminationProject_Repositories.Repositories.Generics;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Repositories.Repositories.InspectionRecords
{
    public class InspectionRecordRepository: GenericRepository<InspectionRecord>, IInspectionRecordRepository
    {
        public InspectionRecordRepository(AppDbContext context) : base(context) 
        {

        }

        public async Task<List<InspectionRecord>> GetFailedInspectionsAsync()
        {
            return await _dbSet.Where(x => x.Result == InspectionResultStatus.Failed).ToListAsync();
        }
    }
}

