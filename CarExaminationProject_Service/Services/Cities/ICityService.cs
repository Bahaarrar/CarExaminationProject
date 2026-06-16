using CarExaminationProject_Repositories.Repositories.Cities;
using CarExaminationProject_Service.DTOs.Cities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Service.Services.Cities
{
    public interface ICityService
    {
        Task<List<CityDto>> GetByProvinceIdAsync(int provinceId);
    }

}
