using ilkerefeipek_20232425024.Entities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ilkerefeipek_20232425024.DAL
{
    public class SupplierDAL
    {
        public List<Supplier> GetAllSuppliers()
        {
            List<Supplier> supplier = new List<Supplier>();

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Suppliers", conn);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    supplier.Add(new Supplier
                    {
                        SupplierID = Convert.ToInt32(reader["SupplierID"]),
                        BrandName = reader["BrandName"].ToString(),
                        PhotoPath = reader["PhotoPath"] != DBNull.Value ? reader["PhotoPath"].ToString() : null,
                        Active = Convert.ToBoolean(reader["Active"])
                    });
                }
            }

            return supplier;
        }

        public void AddSupplier(Supplier supplier)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Suppliers (BrandName, PhotoPath, Active) VALUES (@BrandName, @PhotoPath, @Active)", conn);
                cmd.Parameters.AddWithValue("@BrandName", supplier.BrandName);
                cmd.Parameters.AddWithValue("@PhotoPath", (object)supplier.PhotoPath ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Active", supplier.Active);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateSupplier(Supplier supplier)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("UPDATE Suppliers SET BrandName = @BrandName, PhotoPath = @PhotoPath, Active = @Active WHERE SupplierID = @SupplierID", conn);
                cmd.Parameters.AddWithValue("@BrandName", supplier.BrandName);
                cmd.Parameters.AddWithValue("@PhotoPath", (object)supplier.PhotoPath ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Active", supplier.Active);
                cmd.Parameters.AddWithValue("@SupplierID", supplier.SupplierID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteSupplier(int supplierId)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Suppliers WHERE SupplierID = @SupplierID", conn);
                cmd.Parameters.AddWithValue("@SupplierID", supplierId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}
