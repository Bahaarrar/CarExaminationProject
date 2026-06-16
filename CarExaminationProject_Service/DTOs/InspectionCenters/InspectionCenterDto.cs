using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Service.DTOs.InspectionCenters
{
    public class InspectionCenterDto
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string CityName { get; set; } // include
    }
}
