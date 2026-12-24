using AD_CW01_Winform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AD_CW01_Winform.Infrastructure.Persistence.Configurations
{
    internal class AdministratorConfiguration : IEntityTypeConfiguration<Administrator>
    {
        public void Configure(EntityTypeBuilder<Administrator> builder)
        {
            builder.ToTable("administrator");

            builder.Property(x => x.EmployeeNo).HasColumnName("employee_no").HasMaxLength(30).IsRequired();

            builder.Property(x => x.Department).HasColumnName("department").HasMaxLength(100).IsRequired();
        }
    }
}
