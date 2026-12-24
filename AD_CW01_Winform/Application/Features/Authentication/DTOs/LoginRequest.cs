using System;
using System.Collections.Generic;
using System.Text;

namespace AD_CW01_Winform.Application.Features.Authentication.DTOs
{
    internal class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
