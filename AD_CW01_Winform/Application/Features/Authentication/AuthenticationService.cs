using AD_CW01_Winform.Application.Abstractions.Persistence;
using AD_CW01_Winform.Application.Abstractions.Security;
using AD_CW01_Winform.Application.Features.Authentication.DTOs;
using AD_CW01_Winform.Domain.Entities;
using FluentValidation;

namespace AD_CW01_Winform.Application.Features.Authentication
{
    internal class AuthenticationService
    {
        private readonly IAuthenticationRepository _repository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IValidator<RegisterCustomerRequest> _validator;

        public AuthenticationService(IAuthenticationRepository repository, IPasswordHasher passwordHasher, IValidator<RegisterCustomerRequest> validator)
        {
            _repository = repository;
            _passwordHasher = passwordHasher;
            _validator = validator;
        }
        public async Task<int> RegisterCustomerAsync(RegisterCustomerRequest request, CancellationToken cancellationToken = default)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            string username = request.Username.Trim();
            string nicNo = request.NICNo.Trim().ToUpperInvariant();

            if (await _repository.UsernameExistsAsync(username, cancellationToken))
                throw new InvalidOperationException("Username is already registered.");

            if (await _repository.NicNoExistsAsync(nicNo, cancellationToken))
                throw new InvalidOperationException("NIC number is already registered.");

            var customer = new Customer
            {
                FirstName = request.FirstName.Trim(),
                MiddleName = string.IsNullOrWhiteSpace(request.MiddleName) ? null : request.MiddleName.Trim(),
                LastName = request.LastName.Trim(),
                NICNo = nicNo,
                Address = request.Address.Trim(),
                Username = username,
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                CustomerNo = GenerateCustomerNumber(),

                Contacts = request.ContactNumbers.Select(number => new CustomerContact
                {
                    ContactNo = number.Trim()
                }).ToList()
            };

            return await _repository.AddCustomerAsync(customer, cancellationToken);
        }
        private static string GenerateCustomerNumber()
        {
            return $"CUS-{Guid.NewGuid():N}"[..16].ToUpperInvariant();
        }
    }
}
