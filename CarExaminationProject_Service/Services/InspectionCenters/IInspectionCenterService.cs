using CarExaminationProject_Repositories.Repositories.InspectionCenters;
using CarExaminationProject_Service.DTOs.InspectionCenters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Service.Services.InspectionCenters
{
    public interface IInspectionCenterService
    {
        Task<List<InspectionCenterDto>> GetByCityIdAsync(int cityId);
    }
}
