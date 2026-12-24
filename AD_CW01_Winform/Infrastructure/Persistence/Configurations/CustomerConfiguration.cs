using AD_CW01_Winform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AD_CW01_Winform.Infrastructure.Persistence.Configurations
{
    internal class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("customer");

            builder.Property(x => x.CustomerNo).HasColumnName("customer_no").HasMaxLength(30).IsRequired();

            builder.HasIndex(x => x.CustomerNo).IsUnique().HasDatabaseName("uq_customer_customer_no");
        }
    }
}
