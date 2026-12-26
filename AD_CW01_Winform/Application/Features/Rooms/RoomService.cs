using AD_CW01_Winform.Application.Abstractions.Persistence;
using AD_CW01_Winform.Application.Features.Rooms.DTOs;
using AD_CW01_Winform.Domain.Entities;
using AD_CW01_Winform.Domain.Enums;
using FluentValidation;

namespace AD_CW01_Winform.Application.Features.Rooms;

public class RoomService
{
    private readonly IRoomRepository _repository;
    private readonly IRoomTypeRepository _roomTypeRepository;

    private readonly IValidator<CreateRoomRequest> _createValidator;
    private readonly IValidator<UpdateRoomRequest> _updateValidator;

    public RoomService(
        IRoomRepository repository,
        IRoomTypeRepository roomTypeRepository,
        IValidator<CreateRoomRequest> createValidator,
        IValidator<UpdateRoomRequest> updateValidator)
    {
        _repository = repository;
        _roomTypeRepository = roomTypeRepository;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    // Load all rooms
    public async Task<List<RoomResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var rooms = await _repository.GetAllAsync(cancellationToken);

        return rooms.Select(MapToResponse).ToList();
    }

    // Save a new room
    public async Task<int> CreateAsync(
        CreateRoomRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await _createValidator.ValidateAsync(
            request,
            cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        string roomNo = request.RoomNo.Trim();

        if (await _repository.ExistsByRoomNoAsync(
            roomNo,
            cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException(
                "This room number already exists.");
        }

        var roomType = await _roomTypeRepository.GetByIdAsync(
            request.RoomTypeId,
            cancellationToken);

        if (roomType is null ||
            roomType.Status != RoomTypeStatus.Active)
        {
            throw new InvalidOperationException(
                "Please select an active room type.");
        }

        var room = new Room
        {
            RoomTypeId = request.RoomTypeId,
            RoomNo = roomNo,
            Capacity = request.Capacity,
            Price = request.Price,
            AvailableStatus = AvailabilityStatus.Available
        };

        return await _repository.AddAsync(room, cancellationToken);
    }

    // Update existing room details
    public async Task UpdateAsync(
        UpdateRoomRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await _updateValidator.ValidateAsync(
            request,
            cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var room = await _repository.GetByIdAsync(
            request.RoomId,
            cancellationToken);

        if (room is null)
            throw new KeyNotFoundException("Room was not found.");

        string roomNo = request.RoomNo.Trim();

        if (await _repository.ExistsByRoomNoAsync(
            roomNo,
            request.RoomId,
            cancellationToken))
        {
            throw new InvalidOperationException(
                "Another room already uses this room number.");
        }

        var roomType = await _roomTypeRepository.GetByIdAsync(
            request.RoomTypeId,
            cancellationToken);

        if (roomType is null ||
            roomType.Status != RoomTypeStatus.Active)
        {
            throw new InvalidOperationException(
                "Please select an active room type.");
        }

        room.RoomTypeId = request.RoomTypeId;
        room.RoomNo = roomNo;
        room.Capacity = request.Capacity;
        room.Price = request.Price;

        await _repository.UpdateAsync(room, cancellationToken);
    }

    // Update room availability
    public async Task UpdateAvailabilityAsync(
        int roomId,
        AvailabilityStatus status,
        CancellationToken cancellationToken = default)
    {
        if (roomId <= 0)
            throw new ArgumentException("Invalid room ID.");

        if (!Enum.IsDefined(typeof(AvailabilityStatus), status))
            throw new ArgumentException("Invalid availability status.");

        var room = await _repository.GetByIdAsync(
            roomId,
            cancellationToken);

        if (room is null)
            throw new KeyNotFoundException("Room was not found.");

        room.AvailableStatus = status;

        await _repository.UpdateAsync(room, cancellationToken);
    }

    // Linear Search by room number
    public RoomResponse? SearchByRoomNo(
        List<RoomResponse> rooms,
        string roomNo)
    {
        if (string.IsNullOrWhiteSpace(roomNo))
            return null;

        string searchValue = roomNo.Trim();

        foreach (var room in rooms)
        {
            if (string.Equals(
                room.RoomNo,
                searchValue,
                StringComparison.OrdinalIgnoreCase))
            {
                return room;
            }
        }

        return null;
    }

    // Entity to DTO mapping
    private static RoomResponse MapToResponse(Room room)
    {
        return new RoomResponse
        {
            RoomId = room.RoomId,
            RoomTypeId = room.RoomTypeId,
            RoomNo = room.RoomNo,
            RoomTypeName = room.RoomType.RoomTypeName,
            Capacity = room.Capacity,
            Price = room.Price,
            AvailableStatus = room.AvailableStatus
        };
    }
}