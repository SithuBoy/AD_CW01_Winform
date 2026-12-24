using AD_CW01_Winform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AD_CW01_Winform.Infrastructure.Persistence.Configurations
{
    internal class CustomerContactConfiguration : IEntityTypeConfiguration<CustomerContact>
    {
        public void Configure(EntityTypeBuilder<CustomerContact> builder)
        {
            builder.ToTable("customer_contact");

            builder.HasKey(x => x.ContactId);

            builder.Property(x => x.ContactId).HasColumnName("contact_id").ValueGeneratedOnAdd();

            builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();

            builder.Property(x => x.ContactNo).HasColumnName("contact_no").HasMaxLength(30).IsRequired();

            builder.HasOne(x => x.Customer).WithMany(x => x.Contacts).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.UserId).HasDatabaseName("ix_customer_contact_user_id");
        }
    }
}
