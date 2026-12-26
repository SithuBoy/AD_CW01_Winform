
using AD_CW01_Winform.Domain.Entities;
using AD_CW01_Winform.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AD_CW01_Winform.Infrastructure.Persistence.Configurations;

public class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.ToTable("rooms");

        // Primary Key
        builder.HasKey(r => r.RoomId);

        builder.Property(r => r.RoomId)
            .HasColumnName("room_id")
            .ValueGeneratedOnAdd();

        // Room Type Foreign Key
        builder.Property(r => r.RoomTypeId)
            .HasColumnName("room_type_id")
            .IsRequired();

        // Room Number
        builder.Property(r => r.RoomNo)
            .HasColumnName("room_no")
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(r => r.RoomNo)
            .IsUnique()
            .HasDatabaseName("uq_rooms_room_no");

        // Capacity
        builder.Property(r => r.Capacity)
            .HasColumnName("capacity")
            .IsRequired();

        // Price
        builder.Property(r => r.Price)
            .HasColumnName("price")
            .HasPrecision(10, 2)
            .IsRequired();

        // Available Status
        builder.Property(r => r.AvailableStatus)
            .HasColumnName("available_status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(AvailabilityStatus.Available)
            .IsRequired();

        // Relationship with RoomType
        builder.HasOne(r => r.RoomType)
            .WithMany()
            .HasForeignKey(r => r.RoomTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Database-level validation
        builder.ToTable("rooms", table =>
        {
            table.HasCheckConstraint(
                "ck_rooms_capacity",
                "`capacity` > 0");

            table.HasCheckConstraint(
                "ck_rooms_price",
                "`price` >= 0");
        });
    }
}
