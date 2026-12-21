using HRMSV1.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HRMSV1.Infrastructure.Data
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employees>
    {
        void IEntityTypeConfiguration<Employees>.Configure(EntityTypeBuilder<Employees> builder)
        {
            builder.ToTable("Employees");
            builder.HasKey(x => x.EmployeeId);

            builder.Property(x => x.EmployeeId)
                .HasMaxLength(50)
                .IsRequired();
            builder.Property(x => x.EmployeeName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Designation)
                .HasMaxLength(100)
                .IsRequired();
            builder.Property(x => x.CreationDate)
                .IsRequired();
            builder.Property(x=>x.ModificationDate)
                .IsRequired(false);

        }
    }
}
