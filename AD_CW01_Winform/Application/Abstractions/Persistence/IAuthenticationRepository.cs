using AD_CW01_Winform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AD_CW01_Winform.Application.Abstractions.Persistence
{
    internal interface IAuthenticationRepository
    {
        /// <summary>
        /// This class is responsible for handling authentication-related data operations, such as checking if a username or NIC number exists and adding a new customer to the database.
        /// Also responsible for managing user accounts and their associated data, including contacts for customers.
        /// </summary>

        Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default);
        Task<bool> NicNoExistsAsync(string nicNo, CancellationToken cancellationToken = default);
        Task<int> AddCustomerAsync(Customer customer, CancellationToken cancellationToken = default);
        Task<UserAccount?> GetAccountByUsernameAsync(string username, CancellationToken cancellationToken = default);

    }
}
