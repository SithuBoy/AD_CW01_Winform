using AD_CW01_Winform.Domain.Enums;

namespace AD_CW01_Winform.Domain.Entities;

public class Room
{
    public int RoomId { get; set; }

    public int RoomTypeId { get; set; }

    public string RoomNo { get; set; } = string.Empty;

    public int Capacity { get; set; }

    public decimal Price { get; set; }

    public AvailabilityStatus AvailableStatus { get; set; } = AvailabilityStatus.Available;

    // Navigation property
    public RoomType RoomType { get; set; } = null!;
}