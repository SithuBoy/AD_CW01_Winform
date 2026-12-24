using System;
using System.Collections.Generic;
using System.Text;

namespace AD_CW01_Winform.Domain.Entities
{
    internal class Customer : UserAccount
    {
        public string CustomerNo { get; set; } = string.Empty;
        public ICollection<CustomerContact> Contacts { get; set; } = new List<CustomerContact>();
    }
}
