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
    public class UserModelBuilderConfiguration : BaseModelBuilderConfiguration<User>
    {
        protected override void ApplyEntityConfiguration(EntityTypeBuilder<User> modelBuilder)
        {
            modelBuilder
                .Property(x => x.FullName)
                .HasColumnType("nvarchar(100)")
                .IsRequired();

            modelBuilder
                .Property(x => x.PhoneNumber)
                .HasColumnType("nvarchar(11)")
                .IsRequired();

            modelBuilder
                .HasIndex(x => x.PhoneNumber)
                .IsUnique();

            modelBuilder
                .HasMany(u => u.Cars)
                .WithOne(c => c.User)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
