using ilkerefeipek_20232425024.Entities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ilkerefeipek_20232425024.DAL
{
    public class OrderDetailDAL
    {
        public void AddOrderDetail(OrderDetail detail)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(@"INSERT INTO OrderDetails 
        (OrderID, ProductID, Quantity, UnitPrice, Discount)
        VALUES (@OrderID, @ProductID, @Quantity, @UnitPrice, @Discount)", conn);

                cmd.Parameters.AddWithValue("@OrderID", detail.OrderID);
                cmd.Parameters.AddWithValue("@ProductID", detail.ProductID);
                cmd.Parameters.AddWithValue("@Quantity", detail.Quantity);
                cmd.Parameters.AddWithValue("@UnitPrice", detail.UnitPrice);
                cmd.Parameters.AddWithValue("@Discount", detail.Discount);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Add(OrderDetail d)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(@"INSERT INTO OrderDetails 
            (OrderID, ProductID, Quantity, UnitPrice, Discount)
            VALUES (@OrderID, @ProductID, @Quantity, @UnitPrice, @Discount)", conn);

                cmd.Parameters.AddWithValue("@OrderID", d.OrderID);
                cmd.Parameters.AddWithValue("@ProductID", d.ProductID);
                cmd.Parameters.AddWithValue("@Quantity", d.Quantity);
                cmd.Parameters.AddWithValue("@UnitPrice", d.UnitPrice);
                cmd.Parameters.AddWithValue("@Discount", (object)d.Discount ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}
