using AD_CW01_Winform.Domain.Enums;

namespace AD_CW01_Winform.Application.Features.Rooms.DTOs;

public class RoomResponse
{
    public int RoomId { get; set; }
    public int RoomTypeId { get; set; }
    public string RoomNo { get; set; } = string.Empty;
    public string RoomTypeName { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public decimal Price { get; set; }
    public AvailabilityStatus AvailableStatus { get; set; }
}