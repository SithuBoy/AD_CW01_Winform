using AD_CW01_Winform.Application.Features.Authentication.DTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AD_CW01_Winform.Application.Features.Authentication.Validators
{
    internal class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.Username).NotEmpty().WithMessage("Username is required.");

            RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required.");
        }
    }
}
