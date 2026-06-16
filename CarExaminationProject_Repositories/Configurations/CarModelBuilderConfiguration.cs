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
    public class CarModelBuilderConfiguration : BaseModelBuilderConfiguration<Car>
    {
        protected override void ApplyEntityConfiguration(EntityTypeBuilder<Car> modelBuilder)
        {
            modelBuilder
                .Property(x => x.ShasiNumber)
                .HasMaxLength(50)
                .IsRequired();
            modelBuilder
                .Property(x => x.PlateNumber)
                .HasMaxLength(20)
                .IsRequired();

            modelBuilder
                .HasIndex(x => x.ShasiNumber)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0"); // IsActive ham ezafe kon

            modelBuilder
                .HasMany(c => c.Appointments)
                .WithOne(r => r.Car)
                .HasForeignKey(c => c.CarId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
