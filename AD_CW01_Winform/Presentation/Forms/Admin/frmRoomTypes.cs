using AD_CW01_Winform.Application.Features.RoomTypes;
using AD_CW01_Winform.Application.Features.RoomTypes.DTOs;
using AD_CW01_Winform.Application.Features.RoomTypes.Validators;
using AD_CW01_Winform.Infrastructure.Persistence;
using MaterialSkin3;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AD_CW01_Winform.Presentation.Forms.Admin
{
    public partial class frmRoomTypes : Form
    {
        int selectedRoomTypeId = -1;


        public frmRoomTypes()
        {
            InitializeComponent();
        }

        private async Task LoadRoomTypesAsync()
        {
            using var context = DatabaseContextFactory.Create();

            var repository = new RoomTypeRepository(context);

            var service = new RoomTypeService(
                repository,
                new CreateRoomTypeValidator(),
                new UpdateRoomTypeValidator());

            var roomTypes = await service.GetAllAsync();

            listRoomTypes.Items.Clear();
            listRoomTypes.Items.AddRange(roomTypes.Select(rt => new ListViewItem(new[] { rt.RoomTypeId.ToString(), rt.RoomTypeName, rt.Status.ToString() })).ToArray());
        }

        private async void frmRoomTypes_Load(object sender, EventArgs e)
        {
            await LoadRoomTypesAsync();
        }


    }
}
