using AD_CW01_Winform.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

internal class RoomTypeConfiguration : IEntityTypeConfiguration<RoomType>
{
    public void Configure(EntityTypeBuilder<RoomType> builder)
    {
        builder.ToTable("room_types");

        builder.HasKey(x => x.RoomTypeId);

        builder.Property(x => x.RoomTypeId)
            .HasColumnName("room_type_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.RoomTypeName)
            .HasColumnName("room_type")
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(x => x.RoomTypeName)
            .IsUnique()
            .HasDatabaseName("uq_room_types_room_type");

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasColumnType("enum('Active','Inactive')")
            .HasDefaultValue(RoomTypeStatus.Active)
            .IsRequired();
    }
}