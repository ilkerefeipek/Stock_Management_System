using ilkerefeipek_20232425024.DAL;
using ilkerefeipek_20232425024.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ilkerefeipek_20232425024.BLL
{
    public class DataLoader
    {
        public static List<User> GetUsers()
        {
            return new UserDAL().GetAllUsers();
        }

        public static List<Product> GetProducts()
        {
            return new ProductDAL().GetAllProducts();
        }

        public static List<Supplier> GetSuppliers()
        {
            return new SupplierDAL().GetAllSuppliers();
        }

        public static List<Order> GetOrders()
        {
            return new OrderDAL().GetAllOrders();
        }
    }
}
