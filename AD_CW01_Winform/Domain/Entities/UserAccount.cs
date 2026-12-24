using System;
using System.Collections.Generic;
using System.Text;

namespace AD_CW01_Winform.Domain.Entities
{
    internal abstract class UserAccount
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string NICNo { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
    }
}
