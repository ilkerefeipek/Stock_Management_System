using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ilkerefeipek_20232425024.Entities
{
    public class OrderView
    {
        public int OrderID { get; set; }
        public string UserName { get; set; }
        public string UserSurname { get; set; }
        public DateTime OrderDate { get; set; }
        public string StatusName { get; set; }
    }
}
