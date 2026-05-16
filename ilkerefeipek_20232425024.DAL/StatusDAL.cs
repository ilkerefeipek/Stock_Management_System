using ilkerefeipek_20232425024.Entities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace ilkerefeipek_20232425024.DAL
{
    public class StatusDAL
    {
        public List<Status> GetAllStatuses()
        {
            List<Status> list = new List<Status>();

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Statuses", conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new Status
                    {
                        StatusID = Convert.ToInt32(dr["StatusID"]),
                        StatusName = dr["StatusName"].ToString(),
                        Active = Convert.ToBoolean(dr["Active"])
                    });
                }
                dr.Close();
            }
            return list;
        }
    }
}
