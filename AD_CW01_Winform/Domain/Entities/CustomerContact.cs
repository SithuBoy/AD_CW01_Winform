using System;
using System.Collections.Generic;
using System.Text;

namespace AD_CW01_Winform.Domain.Entities
{
    internal class CustomerContact
    {
        public int ContactId { get; set; }
        public int UserId { get; set; }
        public string ContactNo { get; set; } = string.Empty;
        public Customer Customer { get; set; } = null!;
    }
}
