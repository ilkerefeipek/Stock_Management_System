using ilkerefeipek_20232425024.Entities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ilkerefeipek_20232425024.DAL
{
    public class ProductDAL
    {
        public List<Product> GetAllProducts()
        {
            List<Product> list = new List<Product>();

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Products", conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Product
                    {
                        ProductID = dr["ProductID"] != DBNull.Value ? (int)dr["ProductID"] : 0,
                        ProductName = dr["ProductName"]?.ToString(),
                        UnitPrice = dr["UnitPrice"] != DBNull.Value ? (decimal)dr["UnitPrice"] : 0,
                        Stock = dr["Stock"] != DBNull.Value ? (int)dr["Stock"] : 0,
                        Kdv = dr["Kdv"] != DBNull.Value ? (int?)dr["Kdv"] : null,
                        Discount = dr["Discount"] != DBNull.Value ? (int?)dr["Discount"] : null,
                        AddDate = dr["AddDate"] != DBNull.Value ? (DateTime)dr["AddDate"] :  DateTime.Now,
                        CategoryID = dr["CategoryID"] != DBNull.Value ? (int?)dr["CategoryID"] : null,
                        SupplierID = dr["SupplierID"] != DBNull.Value ? (int)dr["SupplierID"] : 0,
                        Active = dr["Active"] != DBNull.Value ? (bool)dr["Active"] : false
                    });


                }
            }

            return list;
        }

        public void AddProduct(Product p)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(@"INSERT INTO Products 
        (ProductName, UnitPrice, Stock, CategoryID, SupplierID, Discount, Kdv, AddDate, Active) 
        VALUES (@name, @price, @stock, @catid, @supid, @discount, @kdv, GETDATE(), @active)", conn);

                cmd.Parameters.AddWithValue("@name", p.ProductName);
                cmd.Parameters.AddWithValue("@price", p.UnitPrice);
                cmd.Parameters.AddWithValue("@stock", p.Stock);

                cmd.Parameters.AddWithValue("@catid",
                    !p.CategoryID.HasValue || p.CategoryID.Value == 0 ? DBNull.Value : (object)p.CategoryID.Value);

                cmd.Parameters.AddWithValue("@discount",
                    !p.Discount.HasValue || p.Discount.Value == 0 ? DBNull.Value : (object)p.Discount.Value);

                cmd.Parameters.AddWithValue("@kdv",
                    !p.Kdv.HasValue || p.Kdv.Value == 0 ? DBNull.Value : (object)p.Kdv.Value);

                cmd.Parameters.AddWithValue("@supid", p.SupplierID);
                cmd.Parameters.AddWithValue("@active", p.Active);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


        public void UpdateProduct(Product p)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(@"UPDATE Products SET 
                    ProductName=@name, UnitPrice=@price, Stock=@stock, 
                    CategoryID=@catid, SupplierID=@supid, Discount=@discount, 
                    Kdv=@kdv, Active=@active WHERE ProductID=@id", conn);

                cmd.Parameters.AddWithValue("@id", p.ProductID);
                cmd.Parameters.AddWithValue("@name", p.ProductName);
                cmd.Parameters.AddWithValue("@price", p.UnitPrice);
                cmd.Parameters.AddWithValue("@stock", p.Stock);
                cmd.Parameters.AddWithValue("@supid", p.SupplierID);
                cmd.Parameters.AddWithValue("@active", p.Active);
                cmd.Parameters.AddWithValue("@catid",
                    p.CategoryID.HasValue ? (object)p.CategoryID.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@discount",
                    p.Discount == null || p.Discount == 0 ? DBNull.Value : (object)p.Discount);
                cmd.Parameters.AddWithValue("@kdv",
                    p.Kdv == null || p.Kdv == 0 ? DBNull.Value : (object)p.Kdv);



                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void DeleteProduct(int productId)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    SqlCommand deleteDetails = new SqlCommand("DELETE FROM OrderDetails WHERE ProductID = @ProductID", conn, transaction);
                    deleteDetails.Parameters.AddWithValue("@ProductID", productId);
                    int affectedDetails = deleteDetails.ExecuteNonQuery();

                    SqlCommand deleteProduct = new SqlCommand("DELETE FROM Products WHERE ProductID = @ProductID", conn, transaction);
                    deleteProduct.Parameters.AddWithValue("@ProductID", productId);
                    int affectedProduct = deleteProduct.ExecuteNonQuery();

                    if (affectedProduct == 0)
                    {
                        transaction.Rollback();
                        throw new Exception("Ürün bulunamadı veya zaten silinmiş.");
                    }

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception("Silme işlemi başarısız: " + ex.Message);
                }
            }
        }

        public List<Product> GetProductsBySupplierId(int supplierID)
        {
            List<Product> products = new List<Product>();

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Products WHERE SupplierID = @SupplierID", conn);
                cmd.Parameters.AddWithValue("@SupplierID", supplierID);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    products.Add(new Product
                    {
                        ProductID = (int)dr["ProductID"],
                        ProductName = dr["ProductName"].ToString(),
                        UnitPrice = (decimal)dr["UnitPrice"],
                        SupplierID = (int)dr["SupplierID"],
                        Active = (bool)dr["Active"]
                    });
                }
            }
            return products;
        }
    }
}
