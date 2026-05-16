using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ilkerefeipek_20232425024.Entities
{
    public class Message
    {
        public int MessageID { get; set; }
        public int UserID { get; set; }
        public int ProductID { get; set; }
        public string Content { get; set; }
    }
}
