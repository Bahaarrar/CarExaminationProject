using CarExaminationProject_Domain.Entities;
using CarExaminationProject_Repositories.Migrations;
using CarExaminationProject_Repositories.Repositories.Generics;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Repositories.Repositories.Cars
{
    public class CarRepository : GenericRepository<Car>, ICarRepository
    {
        public CarRepository(AppDbContext context) : base(context)
        {
        
        }

        public async Task<List<Car>> GetByUserIdAsync(int userId)
        {
            return await _dbSet.Where(x => x.UserId == userId).ToListAsync();
        }
    }
}
