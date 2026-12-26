using AD_CW01_Winform.Application.Features.Rooms.DTOs;
using FluentValidation;

namespace AD_CW01_Winform.Application.Features.Rooms.Validators;

public class UpdateRoomValidator : AbstractValidator<UpdateRoomRequest>
{
    public UpdateRoomValidator()
    {
        RuleFor(x => x.RoomId)
            .GreaterThan(0)
            .WithMessage("Invalid room ID.");

        RuleFor(x => x.RoomTypeId)
            .GreaterThan(0)
            .WithMessage("Please select a valid room type.");

        RuleFor(x => x.RoomNo)
            .NotEmpty()
            .WithMessage("Room number is required.")
            .MaximumLength(20)
            .WithMessage("Room number cannot exceed 20 characters.");

        RuleFor(x => x.Capacity)
            .GreaterThan(0)
            .WithMessage("Room capacity must be greater than zero.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Room price cannot be negative.");
    }
}