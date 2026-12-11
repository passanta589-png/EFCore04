using System;
using System.Collections.Generic;
using System.Text;

namespace EFCore04.Models
{
    internal class CustomerAccount
    {
        public string OwnerShipType { get; set; }
        public int accountStatus { get; set; }
        public DateTime OwnerShipStartDate { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public int AccountNumber { get; set; }
        public Account Account { get; set; }
    }
}
