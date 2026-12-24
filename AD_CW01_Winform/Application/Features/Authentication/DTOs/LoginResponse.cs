using System;
using System.Collections.Generic;
using System.Text;

namespace AD_CW01_Winform.Application.Features.Authentication.DTOs
{
    internal class LoginResponse
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
