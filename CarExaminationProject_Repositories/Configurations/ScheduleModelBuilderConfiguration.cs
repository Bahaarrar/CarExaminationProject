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
    public class ScheduleModelBuilderConfiguration : BaseModelBuilderConfiguration<Schedule>
    {
        protected override void ApplyEntityConfiguration(EntityTypeBuilder<Schedule> modelBuilder)
        {
            modelBuilder
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Schedule_BookedCount",
                        "[BookedCount] <= Capacity");
                });

            modelBuilder
                .HasOne(x => x.InspectionCenter)
                .WithMany(x => x.Schedules)
                .HasForeignKey(x => x.InspectionCenterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder
                .Property(x => x.BookedCount)
                .IsRequired();
            modelBuilder
                .Property(x => x.StartTime)
                .IsRequired();
            modelBuilder
                .Property(x => x.EndTime)
                .IsRequired();
            modelBuilder
                .Property(x => x.Capacity)
                .IsRequired();

            modelBuilder   // not having duplicate registration in inspection center same day
                 .HasIndex(x => new { /*x.CarId,*/ x.InspectionCenterId, x.BookedCount, x.StartTime, x.EndTime })
                 .IsUnique();
        }
    }
}
