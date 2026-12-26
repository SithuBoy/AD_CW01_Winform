using AD_CW01_Winform.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AD_CW01_Winform.Presentation.Controls
{
    public partial class ucRoomTemplate : UserControl
    {
        public event EventHandler? ShowDetailsClicked;
        public int RoomId { get; private set; }

        public ucRoomTemplate()
        {
            InitializeComponent();

            btnShowDetails.Click += BtnShowDetails_Click;
        }

        private void BtnShowDetails_Click(object? sender, EventArgs e)
        {
            ShowDetailsClicked?.Invoke(this, EventArgs.Empty);
        }

        public void SetRoomDetails(int roomId, string roomNumber, string roomType, AvailabilityStatus status, string Price)
        {
            RoomId = roomId;
            lblRoomNo.Text = roomNumber;
            lblRoomType.Text = roomType;

            switch(status)
            {
                case AvailabilityStatus.Available:
                    lblStatus.Text = "Available";
                    lblStatus.ForeColor = Color.Green;
                    break;
                case AvailabilityStatus.Occupied:
                    lblStatus.Text = "Occupied";
                    lblStatus.ForeColor = Color.Orange;
                    break;
                case AvailabilityStatus.Maintenance:
                    lblStatus.Text = "Maintenance";
                    lblStatus.ForeColor = Color.DarkRed;
                    break;
                case AvailabilityStatus.Unavailable:
                    lblStatus.Text = "Unavailable";
                    lblStatus.ForeColor = Color.Red;
                    break;
                default:
                    lblStatus.Text = "Unknown";
                    lblStatus.ForeColor = Color.Gray;
                    break;
            }

            lblStatus.Text = status.ToString();
            lblPrice.Text = $"LKR. {Price}";
        }
    }
}