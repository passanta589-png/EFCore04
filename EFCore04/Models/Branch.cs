using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
namespace EFCore04.Models
{
    internal class Branch
    {
        [Key]
        public int Code { get; set; }
        public string Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }

        public int ManagerId { get; set; }
        public Manager Manager { get; set; }

        public ICollection<Account> Accounts { get; set; } = new HashSet<Account>();
        public Branch()
        {
            Code = 0;
            Name = "";
            Address = "";
            PhoneNumber = "";
        }

    }
}
