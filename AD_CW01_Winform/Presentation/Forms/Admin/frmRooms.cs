using AD_CW01_Winform.Application.Features.Rooms;
using AD_CW01_Winform.Application.Features.Rooms.DTOs;
using AD_CW01_Winform.Application.Features.Rooms.Validators;
using AD_CW01_Winform.Domain.Enums;
using AD_CW01_Winform.Infrastructure.Persistence;
using AD_CW01_Winform.Presentation.Controls;
using MaterialSkin3.Controls;

namespace AD_CW01_Winform.Presentation.Forms.Admin
{
    public partial class frmRooms : Form
    {
        private List<RoomResponse> _rooms = new();
        private List<RoomType> _roomTypes = new();
        string selectedRoomId = string.Empty;

        public frmRooms()
        {
            InitializeComponent();
            comAvalStatus.UseAccent = false;
            comRoomType.UseAccent = false;

        }

        private void btnRoomTypes_Click(object sender, EventArgs e)
        {
            frmRoomTypes roomTypes = new();
            roomTypes.ShowDialog();
        }

        private async void frmRooms_Load(object sender, EventArgs e)
        {
            await LoadRoomTypesAsync();
            await LoadAllRoomsAsync();

            foreach (var status in Enum.GetValues(typeof(AvailabilityStatus)))
            {
                comAvalStatus.Items.Add(status.ToString());
            }
        }

        private void RoomCard_ShowDetailsClicked(object? sender, EventArgs e)
        {
            RoomResponse room = _rooms.FirstOrDefault(r => r.RoomId == (int)((ucRoomTemplate)sender!).RoomId);

            if (room != null)
            {
                selectedRoomId = room.RoomId.ToString();
                txtRoomNo.Text = room.RoomNo;
                txtCapacity.Text = room.Capacity.ToString();
                txtPrice.Text = room.Price.ToString("F2");
                comRoomType.SelectedIndex = _roomTypes.FindIndex(rt => rt.RoomTypeId == room.RoomTypeId);
                comAvalStatus.SelectedIndex = (int)room.AvailableStatus;
            }

        }

        #region non-ui methods

        private async Task LoadAllRoomsAsync()
        {
            using var context = DatabaseContextFactory.Create();

            var service = new RoomService(new RoomRepository(context), new RoomTypeRepository(context),
                new CreateRoomValidator(),
                new UpdateRoomValidator());

            _rooms = await service.GetAllAsync();

            loadRooms();

            selectedRoomId = string.Empty;
        }

        private async Task SaveRoomAsync()
        {
            using var context = DatabaseContextFactory.Create();

            var service = new RoomService(
                new RoomRepository(context),
                new RoomTypeRepository(context),
                new CreateRoomValidator(),
                new UpdateRoomValidator());

            if (selectedRoomId != string.Empty)
            {
                int roomId = Convert.ToInt32(selectedRoomId);

                RoomResponse? selectedRoom = _rooms.FirstOrDefault(r => r.RoomId == roomId);

                await service.UpdateAsync(new UpdateRoomRequest
                {
                    RoomId = roomId,
                    RoomTypeId = _roomTypes[comRoomType.SelectedIndex].RoomTypeId,
                    RoomNo = txtRoomNo.Text,
                    Capacity = Convert.ToInt32(txtCapacity.Text),
                    Price = txtPrice.Text != string.Empty ? Convert.ToDecimal(txtPrice.Text) : 0,
                });
                cleanUI();
            }
            else
            {
                await service.CreateAsync(new CreateRoomRequest
                {
                    RoomTypeId = _roomTypes[comRoomType.SelectedIndex].RoomTypeId,
                    RoomNo = txtRoomNo.Text,
                    Capacity = Convert.ToInt32(txtCapacity.Text),
                    Price = txtPrice.Text != string.Empty ? Convert.ToDecimal(txtPrice.Text) : 0
                });
                cleanUI();
            }

            await LoadAllRoomsAsync();
        }

        private async Task ChangeRoomAvailabilityAsync(int roomId, AvailabilityStatus status)
        {
            using var context = DatabaseContextFactory.Create();

            var service = new RoomService(
                new RoomRepository(context),
                new RoomTypeRepository(context),
                new CreateRoomValidator(),
                new UpdateRoomValidator());

            await service.UpdateAvailabilityAsync(roomId, status);

            await LoadAllRoomsAsync();

            cleanUI();
        }

        private void SearchRoom(string roomNo)
        {
            using var context = DatabaseContextFactory.Create();

            var service = new RoomService(
                new RoomRepository(context),
                new RoomTypeRepository(context),
                new CreateRoomValidator(),
                new UpdateRoomValidator());

            RoomResponse? result = service.SearchByRoomNo(_rooms, roomNo);

            flpRooms.Controls.Clear();

            if (result is null)
            {
                MessageBox.Show("Room not found.");
                return;
            }
            else
            {
                _rooms.Clear();
                _rooms = result is not null ? new List<RoomResponse> { result } : new List<RoomResponse>();
            }

            loadRooms();
        }

        private async Task LoadRoomTypesAsync()
        {
            using var context = DatabaseContextFactory.Create();

            var repository = new RoomTypeRepository(context);

            _roomTypes = await repository.GetAllAsync();

            var activeRoomTypes = _roomTypes
                .Where(x => x.Status == RoomTypeStatus.Active)
                .ToList();

            comRoomType.DataSource = null;
            comRoomType.DisplayMember = nameof(RoomType.RoomTypeName);
            comRoomType.ValueMember = nameof(RoomType.RoomTypeId);
            comRoomType.DataSource = activeRoomTypes;

            comRoomType.SelectedIndex = activeRoomTypes.Count > 0 ? 0 : -1;
        }

        private void loadRooms()
        {
            flpRooms.Controls.Clear();
            foreach (var room in _rooms)
            {
                string RoomTypeName = _roomTypes.FirstOrDefault(rt => rt.RoomTypeId == room.RoomTypeId)?.RoomTypeName ?? "Unknown";
                ucRoomTemplate roomCard = new();
                roomCard.SetRoomDetails(room.RoomId, $"Room No: {room.RoomId}", $"Room Type: {RoomTypeName}", room.AvailableStatus, $"{room.Price:F2}");
                roomCard.ShowDetailsClicked += RoomCard_ShowDetailsClicked;
                flpRooms.Controls.Add(roomCard);
            }
        }

        #endregion

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtRoomNo.Text) || string.IsNullOrWhiteSpace(txtCapacity.Text) 
                || string.IsNullOrWhiteSpace(txtPrice.Text) || comRoomType.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            await SaveRoomAsync();
        }

        private async void btnSearchRooms_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearchRoom.Text))
            {
                await LoadAllRoomsAsync();
                return;
            }

            SearchRoom(txtSearchRoom.Text);
        }

        private async void btnChangeStatus_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(selectedRoomId))
            {
                MessageBox.Show("Please select a room to change its status.");
                return;
            }

            if(comAvalStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a status to change.");
                return;
            }

            switch(comAvalStatus.SelectedIndex)
            {
                case 0:
                    await ChangeRoomAvailabilityAsync(Convert.ToInt32(selectedRoomId), AvailabilityStatus.Available);
                    cleanUI();
                    break;
                case 1:
                    await ChangeRoomAvailabilityAsync(Convert.ToInt32(selectedRoomId), AvailabilityStatus.Occupied);
                    cleanUI();
                    break;
                case 2:
                    await ChangeRoomAvailabilityAsync(Convert.ToInt32(selectedRoomId), AvailabilityStatus.Maintenance);
                    cleanUI();
                    break;
                case 3:
                    await ChangeRoomAvailabilityAsync(Convert.ToInt32(selectedRoomId), AvailabilityStatus.Unavailable);
                    cleanUI();
                    break;
                default:
                    MessageBox.Show("Invalid status selected.");
                    break;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cleanUI();
        }

        private void cleanUI()
        {
            selectedRoomId = string.Empty;
            txtRoomNo.Clear();
            txtCapacity.Clear();
            txtPrice.Clear();
            comRoomType.SelectedIndex = -1;
            comAvalStatus.SelectedIndex = -1;
            txtRoomNo.Focus();
        }
    }
}
