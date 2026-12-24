using AD_CW01_Winform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AD_CW01_Winform.Infrastructure.Persistence.Configurations
{
    internal class UserAccountConfiguration : IEntityTypeConfiguration<UserAccount>
    {
        public void Configure(EntityTypeBuilder<UserAccount> builder)
        {
            builder.UseTptMappingStrategy();

            builder.ToTable("user_account");

            builder.HasKey(x => x.UserId);

            builder.Property(x => x.UserId).HasColumnName("user_id").ValueGeneratedOnAdd();

            builder.Property(x => x.Username).HasColumnName("username").HasMaxLength(100).IsRequired();

            builder.Property(x => x.PasswordHash).HasColumnName("password_hash").HasMaxLength(255).IsRequired();

            builder.Property(x => x.FirstName).HasColumnName("first_name").HasMaxLength(100).IsRequired();

            builder.Property(x => x.MiddleName).HasColumnName("middle_name").HasMaxLength(100);

            builder.Property(x => x.LastName).HasColumnName("last_name").HasMaxLength(100).IsRequired();

            builder.Property(x => x.NICNo).HasColumnName("nic_no").HasMaxLength(30).IsRequired();

            builder.Property(x => x.Address).HasColumnName("address").HasMaxLength(255).IsRequired();

            builder.HasIndex(x => x.Username).IsUnique().HasDatabaseName("uq_user_account_username");

            builder.HasIndex(x => x.NICNo).IsUnique().HasDatabaseName("uq_user_account_nic_no");
        }
    }
}
