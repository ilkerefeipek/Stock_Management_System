using ilkerefeipek_20232425024.DAL;
using ilkerefeipek_20232425024.Entities;
using System.Collections.Generic;

namespace ilkerefeipek_20232425024.BLL
{
    public class StatusManager
    {
        private readonly StatusDAL _dal = new StatusDAL();

        public List<Status> GetAll()
        {
            return _dal.GetAllStatuses();
        }
    }
}
