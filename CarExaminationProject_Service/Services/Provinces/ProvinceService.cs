using CarExaminationProject_Domain.Entities;
using CarExaminationProject_Repositories.Repositories.Provinces;
using CarExaminationProject_Service.DTOs.Provinces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Service.Services.Provinces
{
    public class ProvinceService : IProvinceService
    {
        private readonly IProvinceRepository _provinceRepository;

        public ProvinceService(IProvinceRepository provinceRepository)
        {
            _provinceRepository = provinceRepository;
        }
        public async Task<int> CreateAsync(CreateProvinceDto dto)
        {
            var province = new Province
            {
                Name = dto.Name
            };

            await _provinceRepository.AddAsync(province);
            await _provinceRepository.SaveChangesAsync();

            return province.Id;
        }

        public async Task<List<ProvinceDto>> GetAllAsync()
        {
            var provinces = await _provinceRepository.GetAllQueryable().ToListAsync();

            return provinces.Select(p => new ProvinceDto
            {
                Id = p.Id,
                Name = p.Name
            }).ToList();
        }
    }
}
