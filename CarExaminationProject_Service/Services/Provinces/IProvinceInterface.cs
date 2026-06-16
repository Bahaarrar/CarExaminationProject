using CarExaminationProject_Service.DTOs.Provinces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Service.Services.Provinces
{
    public interface IProvinceService
    {
        Task<List<ProvinceDto>> GetAllAsync();
       Task<int> CreateAsync(CreateProvinceDto dto);
    }
}
