using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace SalesDatabase.Models
{
    internal class Store
    {
        public int StoreId { get; set; }

        [Column(TypeName = "varchar(80)")]
        [Unicode(true)]
        public string Name { get; set; }
        public decimal Sales { get; set; }
    }
}
