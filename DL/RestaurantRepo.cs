using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace midproject_winform.DL
{
    public class RestaurantRepo
    {
        public List<(int id, string name, string cuisine, string address)> GetAll()
        {
            var list = new List<(int, string, string, string)>();
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("SELECT id, name, cuisine, address FROM restaurants", conn);
                    var r = cmd.ExecuteReader();
                    while (r.Read())
                        list.Add((Convert.ToInt32(r["id"]), r["name"].ToString(), r["cuisine"].ToString(), r["address"].ToString()));
                }
            }
            catch { }
            return list;
        }

        public bool Add(string name, string cuisine, string address)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("INSERT INTO restaurants (name, cuisine, address) VALUES (@n,@c,@a)", conn);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@c", cuisine);
                    cmd.Parameters.AddWithValue("@a", address);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }

        public bool Delete(int id)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("DELETE FROM restaurants WHERE id=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }

        public bool Update(int id, string name, string cuisine, string address)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("UPDATE restaurants SET name=@n, cuisine=@c, address=@a WHERE id=@id", conn);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@c", cuisine);
                    cmd.Parameters.AddWithValue("@a", address);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }
    }
}
