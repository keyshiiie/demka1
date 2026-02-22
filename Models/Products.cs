using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demka1.Models
{
    public class Products
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Unit { get; set; }
        public int Price { get; set; }
        public Providers? Provider { get; set; }
        public Categories? Category { get; set; }
        public int Discount { get; set; }
        public int Count { get; set; }
        public string? Description { get; set; }
        public string? Photo { get; set; }
    }
}
