using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Domain.Entities
{
    public class Province : BaseEntity
    {
        public string Name { get; set; }

        public List<City> Cities { get; set; } = new List<City>();
    }
}
