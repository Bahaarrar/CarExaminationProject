using CarExaminationProject_Repositories.Repositories.InspectionCenters;
using CarExaminationProject_Service.DTOs.InspectionCenters;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Service.Services.InspectionCenters
{
    public class InspectionCenterService : IInspectionCenterService
    {
        private readonly IInspectionCenterRepository _inspectionCenterRepository;

        public InspectionCenterService(IInspectionCenterRepository inspectionCenterRepository)
        { 
            _inspectionCenterRepository = inspectionCenterRepository;
        }

        public async Task<List<InspectionCenterDto>> GetByCityIdAsync(int cityId)
        {
            if (cityId <= 0)
            {
                throw new ArgumentException("CityId is invalid");


            }
            var centers = await _inspectionCenterRepository.GetAllQueryable(c => c.CityId == cityId && c.IsActive)
                .Include(c => c.City)
                .ToListAsync();

            return centers.Select(c => new InspectionCenterDto
            {
                Id = c.Id,
                Name = c.Name,
                CityName = c.City.Name
            }).ToList();
        }
    }
}
