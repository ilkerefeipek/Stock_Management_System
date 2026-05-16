using ilkerefeipek_20232425024.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ilkerefeipek_20232425024.DAL
{
    public class OrderDAL
    {
        public void AddOrder(Order o)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(@"INSERT INTO Orders 
                    (UserID, BillingAddressID, ShippingAddressID, StatusID, OrderDate, TotalAmount, Active)
                        VALUES 
                    (@UserID, @BillingAddressID, @ShippingAddressID, @StatusID, @OrderDate, @TotalAmount, @Active)", conn);

                cmd.Parameters.AddWithValue("@BillingAddressID", o.BillingAddressID);
                cmd.Parameters.AddWithValue("@UserID", o.UserID);
                cmd.Parameters.AddWithValue("@BillingAddressID", o.BillingAddressID);
                cmd.Parameters.AddWithValue("@ShippingAddressID", o.ShippingAddressID);
                cmd.Parameters.AddWithValue("@StatusID", o.StatusID);
                cmd.Parameters.AddWithValue("@OrderDate", o.OrderDate);
                cmd.Parameters.AddWithValue("@TotalAmount", o.TotalAmount);
                cmd.Parameters.AddWithValue("@Active", o.Active);


            }
        }

        public List<Order> GetAllOrders()
        {
            List<Order> list = new List<Order>();

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Orders", conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new Order
                    {
                        OrderID = Convert.ToInt32(dr["OrderID"]),
                        OrderDate = Convert.ToDateTime(dr["OrderDate"]),
                        UserID = Convert.ToInt32(dr["UserID"]),
                        BillingAddressID = dr["BillingAddressID"] != DBNull.Value ? Convert.ToInt32(dr["BillingAddressID"]) : 0,
                        ShippingAddressID = dr["ShippingAddressID"] != DBNull.Value ? Convert.ToInt32(dr["ShippingAddressID"]) : 0,
                        StatusID = Convert.ToInt32(dr["StatusID"])
                    });
                }
                dr.Close();
            }
            return list;
        }

        public int AddOrderAndReturnId(Order order)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(@"
            INSERT INTO Orders (UserID, StatusID, OrderDate, TotalAmount, Active)
            OUTPUT INSERTED.OrderID
            VALUES (@userID, @statusID, @date, @total, @active)", conn);

                cmd.Parameters.AddWithValue("@userID", order.UserID);
                cmd.Parameters.AddWithValue("@statusID", order.StatusID);
                cmd.Parameters.AddWithValue("@date", order.OrderDate);
                cmd.Parameters.AddWithValue("@total", order.TotalAmount);
                cmd.Parameters.AddWithValue("@active", order.Active);

                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public DataTable GetOrderView()
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM vw_UserOrders", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public List<OrderDetail> GetOrderDetails(int orderId)
        {
            List<OrderDetail> list = new List<OrderDetail>();

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM OrderDetails WHERE OrderID = @orderId", conn);
                cmd.Parameters.AddWithValue("@orderId", orderId);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new OrderDetail
                    {
                        OrderDetailID = dr["OrderDetailID"] != DBNull.Value ? (int)dr["OrderDetailID"] : 0,
                        OrderID = dr["OrderID"] != DBNull.Value ? (int)dr["OrderID"] : 0,
                        ProductID = dr["ProductID"] != DBNull.Value ? (int)dr["ProductID"] : 0,
                        Quantity = dr["Quantity"] != DBNull.Value ? (int)dr["Quantity"] : 0,
                        UnitPrice = dr["UnitPrice"] != DBNull.Value ? (decimal)dr["UnitPrice"] : 0,
                        Discount = dr["Discount"] != DBNull.Value ? (decimal?)dr["Discount"] : null,
                    });
                }
            }
            return list;
        }

        public void UpdateOrder(Order order)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(@"UPDATE Orders 
            SET UserID = @UserID, StatusID = @StatusID, BillingAddressID = @BillingAddressID, 
                ShippingAddressID = @ShippingAddressID, TotalAmount = @TotalAmount, Active = @Active 
            WHERE OrderID = @OrderID", conn);

                cmd.Parameters.AddWithValue("@UserID", order.UserID);
                cmd.Parameters.AddWithValue("@StatusID", order.StatusID);
                cmd.Parameters.AddWithValue("@BillingAddressID", order.BillingAddressID);
                cmd.Parameters.AddWithValue("@ShippingAddressID", order.ShippingAddressID);
                cmd.Parameters.AddWithValue("@TotalAmount", order.TotalAmount);
                cmd.Parameters.AddWithValue("@Active", order.Active);
                cmd.Parameters.AddWithValue("@OrderID", order.OrderID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteOrderDetailsByOrderId(int orderId)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM OrderDetails WHERE OrderID = @OrderID", conn);
                cmd.Parameters.AddWithValue("@OrderID", orderId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public Order GetById(int id)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT OrderID, UserID, StatusID, BillingAddressID, ShippingAddressID, " +
                    "OrderDate, TotalAmount, Active FROM Orders WHERE OrderID = @OrderID", conn);

                // 🔧 Parametre ismini sorgudaki ile aynı yap
                cmd.Parameters.AddWithValue("@OrderID", id);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    return new Order
                    {
                        OrderID = (int)dr["OrderID"],
                        UserID = (int)dr["UserID"],
                        StatusID = (int)dr["StatusID"],
                        BillingAddressID = dr["BillingAddressID"] != DBNull.Value ? Convert.ToInt32(dr["BillingAddressID"]) : 0,
                        ShippingAddressID = dr["ShippingAddressID"] != DBNull.Value ? Convert.ToInt32(dr["ShippingAddressID"]) : 0,
                        OrderDate = (DateTime)dr["OrderDate"],
                        TotalAmount = dr["TotalAmount"] != DBNull.Value ? Convert.ToDecimal(dr["TotalAmount"]) : 0,
                        Active = dr["Active"] != DBNull.Value && Convert.ToBoolean(dr["Active"])

                    };
                }
            }
            return null;
        }

        public void DeleteOrder(int orderId)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    SqlCommand deleteDetails = new SqlCommand("DELETE FROM OrderDetails WHERE OrderID = @OrderID", conn, tran);
                    deleteDetails.Parameters.AddWithValue("@OrderID", orderId);
                    deleteDetails.ExecuteNonQuery();

                    SqlCommand deleteOrder = new SqlCommand("DELETE FROM Orders WHERE OrderID = @OrderID", conn, tran);
                    deleteOrder.Parameters.AddWithValue("@OrderID", orderId);
                    deleteOrder.ExecuteNonQuery();

                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

    }
}
