using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace midproject_winform.DL
{
    public class ComplaintRepo
    {
        public bool Submit(int customerId, string subject, string message)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand(
                        "INSERT INTO complaints (customer_id, subject, message, submitted_at) VALUES (@cid,@s,@m,NOW())",
                        conn);
                    cmd.Parameters.AddWithValue("@cid", customerId);
                    cmd.Parameters.AddWithValue("@s", subject);
                    cmd.Parameters.AddWithValue("@m", message);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }

        public List<(int id, string subject, string message, string status, DateTime date)> GetByCustomer(int customerId)
        {
            var list = new List<(int, string, string, string, DateTime)>();
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand(
                        "SELECT id, subject, message, status, submitted_at FROM complaints WHERE customer_id=@cid ORDER BY submitted_at DESC",
                        conn);
                    cmd.Parameters.AddWithValue("@cid", customerId);
                    var r = cmd.ExecuteReader();
                    while (r.Read())
                        list.Add((Convert.ToInt32(r["id"]), r["subject"].ToString(), r["message"].ToString(), r["status"].ToString(), Convert.ToDateTime(r["submitted_at"])));
                }
            }
            catch { }
            return list;
        }
    }
}
