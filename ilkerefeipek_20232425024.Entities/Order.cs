using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ilkerefeipek_20232425024.Entities
{
    public class Order
    {
            public int OrderID { get; set; }
            public DateTime OrderDate { get; set; }
            public int UserID { get; set; }
            public int? BillingAddressID { get; set; }
            public int? ShippingAddressID { get; set; }
            public int StatusID { get; set; }
            public decimal TotalAmount { get; set; }
            public bool Active { get; set; }

    }
}
