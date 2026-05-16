using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ilkerefeipek_20232425024.Entities
{
    public class Supplier
    {
        public int SupplierID { get; set; }
        public string BrandName { get; set; }
        public string PhotoPath { get; set; }
        public bool Active { get; set; }
    }
}
