using CarExaminationProject_Repositories.Repositories.Cities;
using CarExaminationProject_Service.DTOs.Cities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Service.Services.Cities
{

    public class CityService : ICityService
    {
        private readonly ICityRepository _cityRepository;

        public CityService(ICityRepository cityRepository)
        {
            _cityRepository = cityRepository;
        }

        public async Task<List<CityDto>> GetByProvinceIdAsync(int provinceId)
        {
            var cities = await _cityRepository.GetAllQueryable(c => c.ProvinceId == provinceId)
                .Include(c => c.Province)
                .ToListAsync();

            return cities.Select(c => new CityDto
            {
                Id = c.Id,
                Name = c.Name,
                ProvinceName = c.Province.Name
            }).ToList();
        }
    }
}
