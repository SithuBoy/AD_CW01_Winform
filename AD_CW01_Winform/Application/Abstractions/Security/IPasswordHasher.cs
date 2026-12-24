using System;
using System.Collections.Generic;
using System.Text;

namespace AD_CW01_Winform.Application.Abstractions.Security
{
    internal interface IPasswordHasher
    {
        string HashPassword(string password);
        bool VerifyPassword(string password, string storedHash);
    }
}
