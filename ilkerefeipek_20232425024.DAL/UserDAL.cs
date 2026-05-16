using ilkerefeipek_20232425024.DAL;
using ilkerefeipek_20232425024.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace ilkerefeipek_20232425024.DAL
{
    public class UserDAL
    {
        public List<User> GetAllUsers()
        {
            List<User> list = new List<User>();

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Users", conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new User
                    {
                        UserID = (int)dr["UserID"],
                        UserName = dr["UserName"].ToString(),
                        UserSurname = dr["UserSurname"].ToString(),
                        EmailAddres = dr["EmailAddres"].ToString(),
                        IsAdmin = (bool)dr["IsAdmin"],
                        Active = (bool)dr["Active"]
                    });
                }
            }

            return list;
        }

        public void AddUser(User user)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_AddUserr", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserName", user.UserName);
                cmd.Parameters.AddWithValue("@UserSurname", user.UserSurname);
                cmd.Parameters.AddWithValue("@Email", user.EmailAddres);
                cmd.Parameters.AddWithValue("@IsAdmin", user.IsAdmin);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateUser(User user)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateUser", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserID", user.UserID);
                cmd.Parameters.AddWithValue("@UserName", user.UserName);
                cmd.Parameters.AddWithValue("@UserSurname", user.UserSurname);
                cmd.Parameters.AddWithValue("@Email", user.EmailAddres);
                cmd.Parameters.AddWithValue("@IsAdmin", user.IsAdmin);
                cmd.Parameters.AddWithValue("@Active", user.Active);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteUserCascade(int userID)
        {
            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    conn.Open();

                    // 1. Messages
                    SqlCommand cmd1 = new SqlCommand("DELETE FROM Messages WHERE UserID = @UserID", conn);
                    cmd1.Parameters.AddWithValue("@UserID", userID);
                    cmd1.ExecuteNonQuery();

                    // 2. Comments
                    SqlCommand cmd2 = new SqlCommand("DELETE FROM Comments WHERE UserID = @UserID", conn);
                    cmd2.Parameters.AddWithValue("@UserID", userID);
                    cmd2.ExecuteNonQuery();

                    // 3. OrderDetails (önce Address üzerinden gelen Orders'ı bul)
                    SqlCommand cmd3 = new SqlCommand(@"
                DELETE FROM OrderDetails 
                WHERE OrderID IN (
                    SELECT OrderID FROM Orders 
                    WHERE BillingAddressID IN (SELECT AddressID FROM Addresses WHERE UserID = @UserID)
                       OR ShippingAddressID IN (SELECT AddressID FROM Addresses WHERE UserID = @UserID)
                )", conn);
                    cmd3.Parameters.AddWithValue("@UserID", userID);
                    cmd3.ExecuteNonQuery();

                    // 4. Orders
                    SqlCommand cmd4 = new SqlCommand(@"
                DELETE FROM Orders 
                WHERE BillingAddressID IN (SELECT AddressID FROM Addresses WHERE UserID = @UserID)
                   OR ShippingAddressID IN (SELECT AddressID FROM Addresses WHERE UserID = @UserID)
                   OR UserID = @UserID", conn);
                    cmd4.Parameters.AddWithValue("@UserID", userID);
                    cmd4.ExecuteNonQuery();

                    // 5. Addresses
                    SqlCommand cmd5 = new SqlCommand("DELETE FROM Addresses WHERE UserID = @UserID", conn);
                    cmd5.Parameters.AddWithValue("@UserID", userID);
                    cmd5.ExecuteNonQuery();

                    // 6. UserTelephones
                    SqlCommand cmd6 = new SqlCommand("DELETE FROM UserTelephones WHERE UserID = @UserID", conn);
                    cmd6.Parameters.AddWithValue("@UserID", userID);
                    cmd6.ExecuteNonQuery();

                    // 7. Users
                    SqlCommand cmd7 = new SqlCommand("DELETE FROM Users WHERE UserID = @UserID", conn);
                    cmd7.Parameters.AddWithValue("@UserID", userID);
                    cmd7.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Kullanıcı ve tüm ilişkili kayıtlar silinirken hata oluştu:\n\n" + ex.Message);
            }
        }
    }
}

