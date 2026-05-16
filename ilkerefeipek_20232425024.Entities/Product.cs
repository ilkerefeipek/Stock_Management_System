using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ilkerefeipek_20232425024.Entities
{
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int? CategoryID { get; set; }
        public int SupplierID { get; set; }
        public int Stock { get; set; }
        public int? Discount { get; set; }
        public DateTime AddDate { get; set; }
        public int? Kdv { get; set; }
        public bool Active { get; set; }
    }
}
