using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ilkerefeipek_20232425024.Entities
{
    public class User
    {
        public int UserID { get; set; }
        public string FullName => $"{UserName} {UserSurname}";
        public string UserName { get; set; }
        public string UserSurname { get; set; }
        public string EmailAddres { get; set; }
        public bool IsAdmin { get; set; }
        public bool Active { get; set; }
    }
}
