using AD_CW01_Winform.Application.Features.RoomTypes.DTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AD_CW01_Winform.Application.Features.RoomTypes.Validators
{
    internal class UpdateRoomTypeValidator : AbstractValidator<UpdateRoomTypeRequest>
    {
        public UpdateRoomTypeValidator()
        {
            RuleFor(x => x.RoomTypeId)
                .GreaterThan(0)
                .WithMessage("Invalid room type ID.");

            RuleFor(x => x.RoomTypeName)
                .NotEmpty()
                .WithMessage("Room type name is required.")
                .MaximumLength(100)
                .WithMessage("Room type name cannot exceed 100 characters.");
        }
    }
}
