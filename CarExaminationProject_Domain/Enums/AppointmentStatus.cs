using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Domain.Enums
{
    public enum AppointmentStatus
    {
        None,
        Pending,
        Reserved,
        Completed,
        Cancelled,
        Expired,
    }
}
