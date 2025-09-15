using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesDatabase.Models
{
    internal class Sale
    {
        public int SaleId { get; set; }
        public DateTime Date { get; set; } 
        public string Product { get; set; }
        public string Customer { get; set; }
        public string Store { get; set; }

    }
}
