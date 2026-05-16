using ilkerefeipek_20232425024.DAL;
using ilkerefeipek_20232425024.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ilkerefeipek_20232425024.BLL
{
    public class OrderManager
    {
        private readonly OrderDAL _dal = new OrderDAL();

        public void AddOrder(Order o)
        {
            _dal.AddOrder(o);
        }

        public List<Order> GetAllOrders()
        {
            return _dal.GetAllOrders();
        }


        public int AddOrderAndReturnId(Order order)
        {
            return new OrderDAL().AddOrderAndReturnId(order);
        }

        public DataTable GetOrderView()
        {
            return new OrderDAL().GetOrderView();
        }

        public List<OrderDetail> GetOrderDetails(int orderId)
        {
            return new OrderDAL().GetOrderDetails(orderId);
        }

        public void UpdateOrder(Order order)
        {
            new OrderDAL().UpdateOrder(order);
        }

        public void DeleteOrderDetailsByOrderId(int orderId)
        {
            new OrderDAL().DeleteOrderDetailsByOrderId(orderId);
        }

        public Order GetOrderById(int id)
        {
            return new OrderDAL().GetById(id);
        }

        public void Update(Order o)
        {
            new OrderDAL().UpdateOrder(o);
        }

        public void DeleteOrderDetails(int orderId)
        {
            new OrderDAL().DeleteOrderDetailsByOrderId(orderId);
        }

        public void AddOrderDetail(OrderDetail detail)
        {
            new OrderDetailDAL().Add(detail);
        }

        public void Delete(int orderId)
        {
            new OrderDAL().DeleteOrder(orderId);
        }

    }
}
