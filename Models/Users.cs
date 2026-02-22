using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demka1.Models
{
    public class Users
    {
        public int Id { get; set; }
        public Roles? Roles { get; set; }
        public string? Name { get; set; }
        public string? Surname { get; set; }
        public string? Lastname { get; set; }
    }
}
