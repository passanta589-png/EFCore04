using System;
using System.Collections.Generic;
using System.Text;

namespace EFCore04.Models
{
    internal class Transaction
    {
        public int TransactionId { get; set; }
        public DateTime TransactionDate { get; set; }
        public string TransactionType { get; set; }
        public decimal Amount { get; set; }
        public string note { get; set; }

        public int AccountNumber { get; set; }
        public Account Account { get; set; }
    }
}
