using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Domain.Entities
{
    public class Schedule : BaseEntity
    {
        public int InspectionCenterId { get; set; }
        public InspectionCenter InspectionCenter { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public DateTime Date { get; set; }
        public bool IsActive { get; set; }
        public int BookedCount { get; set; }
        public int Capacity { get; set; }

        //public bool HasCapacity()
        //{
        //    return BookedCount < Capacity;
        //}
    }
}