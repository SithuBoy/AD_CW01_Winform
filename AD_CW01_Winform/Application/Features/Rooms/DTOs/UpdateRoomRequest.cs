namespace AD_CW01_Winform.Application.Features.Rooms.DTOs;

public class UpdateRoomRequest
{
    public int RoomId { get; set; }
    public int RoomTypeId { get; set; }
    public string RoomNo { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public decimal Price { get; set; }
}