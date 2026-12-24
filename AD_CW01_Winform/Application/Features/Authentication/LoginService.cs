using AD_CW01_Winform.Application.Abstractions.Persistence;
using AD_CW01_Winform.Application.Abstractions.Security;
using AD_CW01_Winform.Application.Features.Authentication.DTOs;
using AD_CW01_Winform.Domain.Entities;
using FluentValidation;

namespace AD_CW01_Winform.Application.Features.Authentication
{
    internal class LoginService
    {
        private readonly IAuthenticationRepository _repository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IValidator<LoginRequest> _validator;

        public LoginService(IAuthenticationRepository repository, IPasswordHasher passwordHasher, IValidator<LoginRequest> validator)
        {
            _repository = repository;
            _passwordHasher = passwordHasher;
            _validator = validator;
        }

        public async Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            string username = request.Username.Trim();

            UserAccount? account = await _repository.GetAccountByUsernameAsync(username, cancellationToken);

            if (account is null)
                return null;

            bool passwordIsValid = _passwordHasher.VerifyPassword(request.Password, account.PasswordHash);

            if (!passwordIsValid)
                return null;

            string role;

            if (account is Administrator)
                role = "Administrator";
            else if (account is Customer)
                role = "Customer";
            else
                return null;

            string fullName = string.Join(" ", new[] { account.FirstName, account.MiddleName, account.LastName }.Where(x => !string.IsNullOrWhiteSpace(x)));

            return new LoginResponse
            {
                UserId = account.UserId,
                Username = account.Username,
                FullName = fullName,
                Role = role
            };
        }
    }
}
