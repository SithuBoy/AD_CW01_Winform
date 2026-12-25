using AD_CW01_Winform.Application.Abstractions.Persistence;
using AD_CW01_Winform.Application.Features.RoomTypes.DTOs;
using AD_CW01_Winform.Domain.Enums;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AD_CW01_Winform.Application.Features.RoomTypes
{
    internal class RoomTypeService
    {
        private readonly IRoomTypeRepository _repository;
        private readonly IValidator<CreateRoomTypeRequest> _createValidator;
        private readonly IValidator<UpdateRoomTypeRequest> _updateValidator;

        public RoomTypeService(IRoomTypeRepository repository,
            IValidator<CreateRoomTypeRequest> createValidator,
            IValidator<UpdateRoomTypeRequest> updateValidator)
        {
            _repository = repository;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public async Task<List<RoomTypeResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var roomTypes = await _repository.GetAllAsync(cancellationToken);

            return roomTypes.Select(MapToResponse).ToList();
        }

        public async Task<RoomTypeResponse?> GetByIdAsync(int roomTypeId, CancellationToken cancellationToken = default)
        {
            if (roomTypeId <= 0)
                throw new ArgumentException("Invalid room type ID.");

            var roomType = await _repository.GetByIdAsync(roomTypeId, cancellationToken);

            return roomType is null ? null : MapToResponse(roomType);
        }

        public async Task<int> CreateAsync(CreateRoomTypeRequest request, CancellationToken cancellationToken = default)
        {
            var validationResult = await _createValidator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            string name = request.RoomTypeName.Trim();

            if (await _repository.ExistsByNameAsync(name, cancellationToken: cancellationToken))
            {
                throw new InvalidOperationException("This room type already exists.");
            }

            var roomType = new RoomType
            {
                RoomTypeName = name
            };

            return await _repository.AddAsync(roomType, cancellationToken);
        }

        public async Task UpdateAsync(UpdateRoomTypeRequest request, CancellationToken cancellationToken = default)
        {
            var validationResult = await _updateValidator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            var roomType = await _repository.GetByIdAsync(request.RoomTypeId, cancellationToken);

            if (roomType is null)
                throw new KeyNotFoundException("Room type was not found.");

            string name = request.RoomTypeName.Trim();

            if (await _repository.ExistsByNameAsync(name, request.RoomTypeId, cancellationToken))
            {
                throw new InvalidOperationException(
                    "Another room type already uses this name.");
            }

            roomType.RoomTypeName = name;

            await _repository.UpdateAsync(roomType, cancellationToken);
        }

        public async Task DeleteAsync(int roomTypeId, CancellationToken cancellationToken = default)
        {
            if (roomTypeId <= 0)
                throw new ArgumentException("Invalid room type ID.");

            var roomType = await _repository.GetByIdAsync(roomTypeId,cancellationToken);

            if (roomType is null)
                throw new KeyNotFoundException("Room type was not found.");

            await _repository.DeleteAsync(roomType, cancellationToken);
        }

        public async Task ChangeStatusAsync(int roomTypeId, RoomTypeStatus status,
            CancellationToken cancellationToken = default)
        {
            if (roomTypeId <= 0)
                throw new ArgumentException("Invalid room type ID.");

            var roomType = await _repository.GetByIdAsync(roomTypeId, cancellationToken);

            if (roomType is null)
                throw new KeyNotFoundException("Room type was not found.");

            roomType.Status = status;

            await _repository.UpdateAsync(roomType, cancellationToken);
        }

        private static RoomTypeResponse MapToResponse(RoomType roomType)
        {
            return new RoomTypeResponse
            {
                RoomTypeId = roomType.RoomTypeId,
                RoomTypeName = roomType.RoomTypeName,
                Status = roomType.Status
            };
        }
    }
}
