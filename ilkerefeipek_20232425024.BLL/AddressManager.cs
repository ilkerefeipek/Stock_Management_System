using ilkerefeipek_20232425024.DAL;
using ilkerefeipek_20232425024.Entities;
using System.Collections.Generic;

namespace ilkerefeipek_20232425024.BLL
{
    public class AddressManager
    {
        private readonly AddressDAL _dal = new AddressDAL();

        public List<Address> GetByUser(int userId)
        {
            return _dal.GetAddressesByUser(userId);
        }

        public List<Address> GetAll()
        {
            return new AddressDAL().GetAll();
        }
    }
}
