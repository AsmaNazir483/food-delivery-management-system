using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using midproject_winform.BL;

namespace midproject_winform.DL
{
    public class CustomerRepo
    {
        public bool Register(string name, string phone, string address, string email, string password)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string q = "INSERT INTO customers (name, phone, address, email, password) VALUES (@n,@p,@a,@e,@pw)";
                    var cmd = new MySqlCommand(q, conn);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@p", phone);
                    cmd.Parameters.AddWithValue("@a", address);
                    cmd.Parameters.AddWithValue("@e", email);
                    cmd.Parameters.AddWithValue("@pw", password);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }

        public int Login(string email, string password)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string q = "SELECT id FROM customers WHERE email=@e AND password=@p";
                    var cmd = new MySqlCommand(q, conn);
                    cmd.Parameters.AddWithValue("@e", email);
                    cmd.Parameters.AddWithValue("@p", password);
                    var result = cmd.ExecuteScalar();
                    if (result != null) return Convert.ToInt32(result);
                    return -1;
                }
            }
            catch { return -1; }
        }

        public Customer GetById(int id)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string q = "SELECT name, phone, address FROM customers WHERE id=@id";
                    var cmd = new MySqlCommand(q, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    var r = cmd.ExecuteReader();
                    if (r.Read())
                        return new Customer(r["name"].ToString(), r["address"].ToString(), r["phone"].ToString());
                    return null;
                }
            }
            catch { return null; }
        }

        public bool EmailExists(string email)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("SELECT COUNT(*) FROM customers WHERE email=@e", conn);
                    cmd.Parameters.AddWithValue("@e", email);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
            catch { return false; }
        }

        public List<(int id, string name, string email, string phone, string address)> GetAll()
        {
            var list = new List<(int, string, string, string, string)>();
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("SELECT id, name, email, phone, address FROM customers ORDER BY id", conn);
                    var r = cmd.ExecuteReader();
                    while (r.Read())
                        list.Add((Convert.ToInt32(r["id"]), r["name"].ToString(), r["email"].ToString(),
                            r["phone"].ToString(), r["address"].ToString()));
                }
            }
            catch { }
            return list;
        }

        public bool Delete(int id)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("DELETE FROM customers WHERE id=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }
    }
}
