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
    public class ProvinceModelBuilderConfiguration : BaseModelBuilderConfiguration<Province>
    {
        protected override void ApplyEntityConfiguration(EntityTypeBuilder<Province> modelBuilder)
        {
            modelBuilder
                .Property(x => x.Name)
                .HasMaxLength(50)
                .IsRequired();

            modelBuilder
                  .HasMany(p => p.Cities)
                  .WithOne(c => c.Province)
                  .HasForeignKey(c => c.ProvinceId)
                  .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
