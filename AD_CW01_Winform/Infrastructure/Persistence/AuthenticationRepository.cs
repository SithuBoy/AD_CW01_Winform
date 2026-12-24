using AD_CW01_Winform.Application.Abstractions.Persistence;
using AD_CW01_Winform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AD_CW01_Winform.Infrastructure.Persistence
{
    internal class AuthenticationRepository : IAuthenticationRepository
    {
        private readonly HotelDbContext _context;
        public AuthenticationRepository(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default)
        {
            return await _context.UserAccounts.AnyAsync(x => x.Username == username, cancellationToken);
        }
        
        public async Task<bool> NicNoExistsAsync(string nicNo,CancellationToken cancellationToken = default)
        {
            return await _context.UserAccounts.AnyAsync(x => x.NICNo == nicNo, cancellationToken);
        }

        public async Task<int> AddCustomerAsync(Customer customer, CancellationToken cancellationToken = default)
        {
            await _context.Customers.AddAsync(customer, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return customer.UserId;
        }
        public async Task<UserAccount?> GetAccountByUsernameAsync(string username,CancellationToken cancellationToken = default)
        {
            return await _context.UserAccounts.FirstOrDefaultAsync(x => x.Username == username,cancellationToken);
        }
    }
}
