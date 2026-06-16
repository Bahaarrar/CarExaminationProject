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
    public class InspectionCenterModelBuilderConfiguration : BaseModelBuilderConfiguration<InspectionCenter>
    {
        protected override void ApplyEntityConfiguration(EntityTypeBuilder<InspectionCenter> modelBuilder)
        {
            modelBuilder
                .Property(x => x.Name)
                .HasMaxLength(200)
                .IsRequired();
            modelBuilder
                .Property(x => x.Address)
                .HasMaxLength(500)
                .IsRequired();

            modelBuilder
                   .HasMany(ic => ic.Schedules)
                   .WithOne(s => s.InspectionCenter)
                   .HasForeignKey(s => s.InspectionCenterId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
