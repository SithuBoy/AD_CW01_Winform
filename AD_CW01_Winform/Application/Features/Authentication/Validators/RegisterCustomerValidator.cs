using AD_CW01_Winform.Application.Features.Authentication.DTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AD_CW01_Winform.Application.Features.Authentication.Validators
{
    internal class RegisterCustomerValidator : AbstractValidator<RegisterCustomerRequest>
    {
        public RegisterCustomerValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().WithMessage("First name is required.").MaximumLength(100);

            RuleFor(x => x.MiddleName).MaximumLength(100);

            RuleFor(x => x.LastName).NotEmpty().WithMessage("Last name is required.").MaximumLength(100);

            RuleFor(x => x.NICNo).NotEmpty().WithMessage("NIC number is required.").Must(ValidateNIC).WithMessage("Enter a valid NIC number.");

            RuleFor(x => x.Address).NotEmpty().WithMessage("Address is required.").MaximumLength(255);

            RuleFor(x => x.ContactNumbers).NotNull().Must(x => x.Count > 0).WithMessage("At least one contact number is required.");

            RuleForEach(x => x.ContactNumbers).NotEmpty().Matches(@"^\d{10}$").WithMessage("Contact numbers must contain exactly 10 digits.");

            RuleFor(x => x.ContactNumbers).Must(IsContactUnique).WithMessage("Duplicate contact numbers are not allowed.");

            RuleFor(x => x.Username).NotEmpty().WithMessage("Username is required.").MinimumLength(4).MaximumLength(100);

            RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required.").MinimumLength(8).WithMessage("Password must contain at least 8 characters.");
        }

        private static bool ValidateNIC(string nic)
        {
            if (string.IsNullOrWhiteSpace(nic))
                return false;

            return System.Text.RegularExpressions.Regex.IsMatch(
                nic.Trim(),
                @"^(?:\d{9}[VvXx]|\d{12})$");
        }

        private static bool IsContactUnique(List<string> contacts)
        {
            if (contacts is null)
                return false;

            return contacts.Distinct(StringComparer.Ordinal).Count() == contacts.Count;
        }
    }
}
