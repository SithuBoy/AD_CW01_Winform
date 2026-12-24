using System;
using System.Collections.Generic;
using System.Text;

namespace AD_CW01_Winform.Application.Features.Authentication.DTOs
{
    internal class RegisterCustomerRequest
    {
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string NICNo { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public List<string> ContactNumbers { get; set; } = new();
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
