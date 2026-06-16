using CarExaminationProject_Domain.Entities;
using CarExaminationProject_Repositories.Migrations;
using CarExaminationProject_Repositories.Repositories.Generics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Repositories.Repositories.Provinces
{
    public class ProvinceRepository : GenericRepository<Province> , IProvinceRepository
    {
        public ProvinceRepository(AppDbContext context) : base(context)
        {
            
        }
    }
}
