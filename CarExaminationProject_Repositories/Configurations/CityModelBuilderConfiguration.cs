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
    public class CityModelBuilderConfiguration : BaseModelBuilderConfiguration<City>
    {
        protected override void ApplyEntityConfiguration(EntityTypeBuilder<City> modelBuilder)
        {
            modelBuilder
                .Property(x => x.Name)
                .HasMaxLength(50)
                .IsRequired();

            modelBuilder
                   .HasMany(c => c.InspectionCenters)
                   .WithOne(ic => ic.City)
                   .HasForeignKey(ic => ic.CityId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
