using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using midproject_winform.BL;

namespace midproject_winform.DL
{
    public class MenuItemRepo
    {
        public List<(int id, string name, float price)> GetByRestaurantFull(int restaurantId)
        {
            var list = new List<(int, string, float)>();
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("SELECT id, name, price FROM menu_items WHERE restaurant_id=@rid", conn);
                    cmd.Parameters.AddWithValue("@rid", restaurantId);
                    var r = cmd.ExecuteReader();
                    while (r.Read())
                        list.Add((Convert.ToInt32(r["id"]), r["name"].ToString(), Convert.ToSingle(r["price"])));
                }
            }
            catch { }
            return list;
        }

        public List<Menuitems> GetByRestaurant(int restaurantId)
        {
            var list = new List<Menuitems>();
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("SELECT name, price FROM menu_items WHERE restaurant_id=@rid", conn);
                    cmd.Parameters.AddWithValue("@rid", restaurantId);
                    var r = cmd.ExecuteReader();
                    while (r.Read())
                        list.Add(new Menuitems(r["name"].ToString(), Convert.ToSingle(r["price"])));
                }
            }
            catch { }
            return list;
        }

        public void Add(Menuitems item, int restaurantId)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("INSERT INTO menu_items (name, price, restaurant_id) VALUES (@n,@p,@rid)", conn);
                    cmd.Parameters.AddWithValue("@n", item.getname());
                    cmd.Parameters.AddWithValue("@p", item.getprice());
                    cmd.Parameters.AddWithValue("@rid", restaurantId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        public bool Delete(int id)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("DELETE FROM menu_items WHERE id=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }

        public bool Update(int id, string name, float price)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("UPDATE menu_items SET name=@n, price=@p WHERE id=@id", conn);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@p", price);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }
    }
}
