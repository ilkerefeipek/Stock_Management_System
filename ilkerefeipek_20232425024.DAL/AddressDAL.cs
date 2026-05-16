using ilkerefeipek_20232425024.Entities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace ilkerefeipek_20232425024.DAL
{
    public class AddressDAL
    {
        public List<Address> GetAddressesByUser(int userId)
        {
            List<Address> list = new List<Address>();

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Addresses WHERE UserID = @id", conn);
                cmd.Parameters.AddWithValue("@id", userId);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new Address
                    {
                        AddressID = Convert.ToInt32(dr["AddressID"]),
                        UserID = Convert.ToInt32(dr["UserID"]),
                        AddressType = dr["AddressType"].ToString(),
                        AddressLine = dr["AddressLine"].ToString(),
                        City = dr["City"].ToString(),
                        State = dr["State"]?.ToString(),
                        PostalCode = dr["PostalCode"]?.ToString(),
                        Country = dr["Country"].ToString(),
                        PhoneNumber = dr["PhoneNumber"]?.ToString(),
                        Active = Convert.ToBoolean(dr["Active"]),
                        CreatedAt = Convert.ToDateTime(dr["CreatedAt"])
                    });
                }
                dr.Close();
            }
            return list;
        }

        public List<Address> GetAll()
        {
            List<Address> list = new List<Address>();

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT AddressID, AddressLine FROM Addresses", conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Address
                    {
                        AddressID = (int)dr["AddressID"],
                        AddressLine = dr["AddressLine"].ToString()
                    });
                }
            }

            return list;
        }
    }
}
