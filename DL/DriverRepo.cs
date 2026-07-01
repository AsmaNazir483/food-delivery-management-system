using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using midproject_winform.BL;

namespace midproject_winform.DL
{
    public class DriverRepo
    {
        public (string name, string phone) GetFreeDriver()
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("SELECT id, name, phone FROM drivers WHERE is_available=1 LIMIT 1", conn);
                    var r = cmd.ExecuteReader();
                    if (r.Read())
                        return (r["name"].ToString(), r["phone"].ToString());
                }
            }
            catch { }
            return ("N/A", "N/A");
        }

        public void SetAvailability(string driverName, bool available)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("UPDATE drivers SET is_available=@a WHERE name=@n", conn);
                    cmd.Parameters.AddWithValue("@a", available ? 1 : 0);
                    cmd.Parameters.AddWithValue("@n", driverName);
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        public List<(int id, string name, string phone, string vehicleReg, bool isAvailable)> GetAllFull()
        {
            var list = new List<(int, string, string, string, bool)>();
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("SELECT id, name, phone, vehicle_reg, is_available FROM drivers", conn);
                    var r = cmd.ExecuteReader();
                    while (r.Read())
                        list.Add((Convert.ToInt32(r["id"]), r["name"].ToString(), r["phone"].ToString(),
                            r["vehicle_reg"].ToString(), Convert.ToInt32(r["is_available"]) == 1));
                }
            }
            catch { }
            return list;
        }

        public List<Driver> GetAll()
        {
            var list = new List<Driver>();
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("SELECT name, vehicle_reg, is_available FROM drivers", conn);
                    var r = cmd.ExecuteReader();
                    while (r.Read())
                    {
                        var d = new Driver(r["name"].ToString(), r["vehicle_reg"].ToString());
                        if (Convert.ToInt32(r["is_available"]) == 0) d.acceptorder();
                        list.Add(d);
                    }
                }
            }
            catch { }
            return list;
        }

        public bool Add(string name, string phone, string vehicleReg)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("INSERT INTO drivers (name, phone, vehicle_reg, is_available) VALUES (@n,@p,@v,1)", conn);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@p", phone);
                    cmd.Parameters.AddWithValue("@v", vehicleReg);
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
                    var cmd = new MySqlCommand("DELETE FROM drivers WHERE id=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }

        public bool Update(int id, string name, string phone, string vehicleReg, bool isAvailable)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("UPDATE drivers SET name=@n, phone=@p, vehicle_reg=@v, is_available=@a WHERE id=@id", conn);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@p", phone);
                    cmd.Parameters.AddWithValue("@v", vehicleReg);
                    cmd.Parameters.AddWithValue("@a", isAvailable ? 1 : 0);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }
    }
}
