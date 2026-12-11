using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace EFCore04.Models
{
    internal class Account
    {
        [Key]
        public int AccountNumber { get; set; }
        public string CurrentBalance { get; set; }
        public string AccountType { get; set; }
        public DateTime OpenDate { get; set; }

        public int BranchId { get; set; }
        public Branch Branches { get; set; }
        public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new HashSet<CustomerAccount>();
        public ICollection<Transaction> Transactions { get; set; } = new HashSet<Transaction>();
    }
}
