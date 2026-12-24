using System;
using System.Collections.Generic;
using System.Text;

namespace AD_CW01_Winform.Domain.Entities
{
    internal class Administrator : UserAccount
    {
        public string EmployeeNo { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
    }
}
