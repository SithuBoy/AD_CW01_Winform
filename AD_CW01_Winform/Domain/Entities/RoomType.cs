using AD_CW01_Winform.Domain.Enums;

public class RoomType
{
    public int RoomTypeId { get; set; }
    public string RoomTypeName { get; set; } = string.Empty;
    public RoomTypeStatus Status { get; set; } = RoomTypeStatus.Active;
}