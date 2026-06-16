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
    public class InspectionRecordModelBuilderConfiguration : BaseModelBuilderConfiguration<InspectionRecord>
    {

        protected override void ApplyEntityConfiguration(EntityTypeBuilder<InspectionRecord> modelBuilder)
        {
            // Table Name 
            //modelBuilder.ToTable("InspectionRecords");

            // Properties
            modelBuilder
                       .Property(x => x.InspectionDate)
                       .IsRequired();

            modelBuilder
                       .Property(x => x.Result)
                       .HasMaxLength(50)
                       .IsRequired();

            modelBuilder
                       .Property(x => x.Notes)
                       .HasMaxLength(1000)
                       .IsRequired();



            // each car inspection history
            modelBuilder
                       .HasOne(x => x.Car)
                       .WithMany(x => x.InspectionRecords)
                       .HasForeignKey(x => x.CarId)
                       .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
