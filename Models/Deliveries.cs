using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demka1.Models
{
    public class Deliveries
    {
        public int Id { get; set; }
        public DateTime DateDelivery { get; set; }
        public int IdUser { get; set; }
        public Statuses? Status { get; set; }
    }
}
