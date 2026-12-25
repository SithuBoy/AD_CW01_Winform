using AD_CW01_Winform.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace AD_CW01_Winform.Application.Features.RoomTypes.DTOs
{
    internal class RoomTypeResponse
    {
        public int RoomTypeId { get; set; }

        public string RoomTypeName { get; set; } = string.Empty;
        public RoomTypeStatus Status { get; set; }
    }
}
