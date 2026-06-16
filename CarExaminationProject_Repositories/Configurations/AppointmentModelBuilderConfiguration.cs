using CarExaminationProject_Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Repositories.Configurations
{
    public class AppointmentModelBuilderConfiguration : BaseModelBuilderConfiguration<Appointment>
    {
        protected override void ApplyEntityConfiguration(EntityTypeBuilder<Appointment> modelBuilder)
        {
            modelBuilder
                .Property(x => x.AppointmentDate)
                .IsRequired();

            // cars relation
            modelBuilder
                   .HasOne(a => a.Car)
                   .WithMany(c => c.Appointments)
                   .HasForeignKey(a => a.CarId)
                   .OnDelete(DeleteBehavior.Restrict);

            //  inspection center relation 
            modelBuilder
                   .HasOne(a => a.InspectionCenter)
                   .WithMany(ic => ic.Appointments)
                   .HasForeignKey(a => a.InspectionCenterId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Each car can not have 2 appointment in certain date and car
            modelBuilder
                   .HasIndex(x => new { x.CarId, x.AppointmentDate })
                   .IsUnique()
                   .HasFilter("[IsDeleted] = 0");


        }
    }
}
