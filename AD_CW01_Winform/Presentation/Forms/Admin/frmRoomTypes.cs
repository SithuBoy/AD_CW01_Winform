using AD_CW01_Winform.Application.Features.RoomTypes;
using AD_CW01_Winform.Application.Features.RoomTypes.DTOs;
using AD_CW01_Winform.Application.Features.RoomTypes.Validators;
using AD_CW01_Winform.Domain.Enums;
using AD_CW01_Winform.Infrastructure.Persistence;
using FluentValidation;
using Org.BouncyCastle.Asn1.Cmp;
using System.Data;

namespace AD_CW01_Winform.Presentation.Forms.Admin
{
    public partial class frmRoomTypes : Form
    {
        int selectedRoomTypeId = -1;

        List<RoomTypeResponse> types = new List<RoomTypeResponse>();

        public frmRoomTypes()
        {
            InitializeComponent();
        }

        private async Task LoadRoomTypesAsync()
        {
            try
            {
                using var context = DatabaseContextFactory.Create();

                var repository = new RoomTypeRepository(context);

                var service = new RoomTypeService(
                    repository,
                    new CreateRoomTypeValidator(),
                    new UpdateRoomTypeValidator());

                types = await service.GetAllAsync();

                listRoomTypes.DataSource = null;
                listRoomTypes.DataSource = types;
                listRoomTypes.DisplayMember = "RoomTypeName";

                listRoomTypes.SelectedIndex = -1;
                txtRoomType.Text = string.Empty;
            }
            catch
            {
                MessageBox.Show("An error occurred while loading room types.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void frmRoomTypes_Load(object sender, EventArgs e)
        {
            await LoadRoomTypesAsync();
        }

        private async Task SaveRoomTypeAsync()
        {
            try
            {
                string name = txtRoomType.Text.Trim();

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Please enter a room type name.", "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                using var context = DatabaseContextFactory.Create();

                var repository = new RoomTypeRepository(context);

                var service = new RoomTypeService(repository,
                    new CreateRoomTypeValidator(),
                    new UpdateRoomTypeValidator());


                if (listRoomTypes.SelectedItem is RoomTypeResponse selected)
                {
                    await service.UpdateAsync(new UpdateRoomTypeRequest
                    {
                        RoomTypeId = selected.RoomTypeId,
                        RoomTypeName = name
                    });

                    RoomTypeStatus status = RoomTypeStatus.Active;

                    if (radInactive.Checked)
                    {
                        status = RoomTypeStatus.Inactive;
                    }

                    await service.ChangeStatusAsync(selected.RoomTypeId, status);

                    MessageBox.Show("Room type updated successfully.", "Update Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    await service.CreateAsync(new CreateRoomTypeRequest
                    {
                        RoomTypeName = name
                    });

                    MessageBox.Show("Room type added successfully.", "Create Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                await LoadRoomTypesAsync();
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(string.Join(Environment.NewLine, ex.Errors.Select(e => e.ErrorMessage)), "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            await SaveRoomTypeAsync();
        }

        private void listRoomTypes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listRoomTypes.SelectedItem is RoomTypeResponse selected)
            {
                selectedRoomTypeId = selected.RoomTypeId;
                txtRoomType.Text = selected.RoomTypeName;
                if (selected.Status == RoomTypeStatus.Active)
                {
                    radActive.Checked = true;
                }
                else
                {
                    radInactive.Checked = true;
                }
            }
            else
            {
                selectedRoomTypeId = -1;
                txtRoomType.Text = string.Empty;
                radActive.Checked = true;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearUI();
        }

        private void ClearUI()
        {
            listRoomTypes.SelectedIndex = -1;
            txtRoomType.Text = string.Empty;
            radActive.Checked = true;
        }
    }
}
