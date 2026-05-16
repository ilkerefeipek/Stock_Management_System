using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ilkerefeipek_20232425024.Entities
{
    public class Status
    {
        public int StatusID { get; set; }
        public string StatusName { get; set; }
        public bool Active { get; set; }

        public override string ToString() => StatusName;
    }
}
