using CarExaminationProject_Domain.Entities;
using CarExaminationProject_Repositories.Repositories.Generics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Repositories.Repositories.Cars
{
    public interface ICarRepository : IGenericRepository<Car>
    {
        Task<List<Car>> GetByUserIdAsync(int userId);
    }
}
