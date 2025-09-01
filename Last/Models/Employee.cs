using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Last.Models
{
    internal class Employee // Abstract In TPCC :to not any one can create instance from him
    {
        public int Id { get; set; }
        public int? Age { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
    }
}
