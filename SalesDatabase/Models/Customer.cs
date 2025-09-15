using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace SalesDatabase.Models
{
    internal class Customer
    {
        public int CustomerId { get; set; }

        [Column(TypeName ="varchar(100)")]
        [Unicode(true)]
        public string Name { get; set; }

        [Column(TypeName = "varchar(80)")]
        [Unicode(false)]
        public string Email { get; set; }
        public string CreaditCardNumber { get; set; }
        public decimal Sales { get; set; }
    }
}
