using CarExaminationProject_Domain.Entities;
using CarExaminationProject_Repositories.Migrations;
using CarExaminationProject_Repositories.Repositories.Generics;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Repositories.Repositories.Users
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        
        }

        public async Task<User?> GetByPhoneNumberAsync(string PhoneNumber)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.PhoneNumber == PhoneNumber);
        }
    }
}
