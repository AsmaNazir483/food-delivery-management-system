using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using midproject_winform.BL;

namespace midproject_winform.DL
{
    public class OrderRepo
    {
        public int PlaceOrder(int customerId, int restaurantId, string items, float total, string driverName)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand(
                        "INSERT INTO orders (customer_id, restaurant_id, items, total_amount, status, driver_name, order_date) VALUES (@cid,@rid,@items,@total,'Pending',@driver,NOW()); SELECT LAST_INSERT_ID();",
                        conn);
                    cmd.Parameters.AddWithValue("@cid", customerId);
                    cmd.Parameters.AddWithValue("@rid", restaurantId);
                    cmd.Parameters.AddWithValue("@items", items);
                    cmd.Parameters.AddWithValue("@total", total);
                    cmd.Parameters.AddWithValue("@driver", driverName);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch { return -1; }
        }

        public List<Order> GetByCustomer(int customerId)
        {
            var list = new List<Order>();
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand(
                        @"SELECT o.id, c.name as cname, r.name as rname, o.items, o.total_amount, o.status, 
                          o.driver_name, IFNULL(d.phone,'N/A') as dphone, o.order_date
                          FROM orders o
                          JOIN customers c ON o.customer_id = c.id
                          JOIN restaurants r ON o.restaurant_id = r.id
                          LEFT JOIN drivers d ON d.name = o.driver_name
                          WHERE o.customer_id = @cid
                          ORDER BY o.order_date DESC", conn);
                    cmd.Parameters.AddWithValue("@cid", customerId);
                    var r = cmd.ExecuteReader();
                    while (r.Read())
                        list.Add(new Order(
                            Convert.ToInt32(r["id"]),
                            r["cname"].ToString(),
                            r["rname"].ToString(),
                            r["items"].ToString(),
                            Convert.ToSingle(r["total_amount"]),
                            r["status"].ToString(),
                            r["driver_name"].ToString(),
                            r["dphone"].ToString(),
                            Convert.ToDateTime(r["order_date"])
                        ));
                }
            }
            catch { }
            return list;
        }

        public List<Order> GetAll()
        {
            var list = new List<Order>();
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand(
                        @"SELECT o.id, c.name as cname, r.name as rname, o.items, o.total_amount, o.status,
                          o.driver_name, IFNULL(d.phone,'N/A') as dphone, o.order_date
                          FROM orders o
                          JOIN customers c ON o.customer_id = c.id
                          JOIN restaurants r ON o.restaurant_id = r.id
                          LEFT JOIN drivers d ON d.name = o.driver_name
                          ORDER BY o.order_date DESC", conn);
                    var r = cmd.ExecuteReader();
                    while (r.Read())
                        list.Add(new Order(
                            Convert.ToInt32(r["id"]),
                            r["cname"].ToString(),
                            r["rname"].ToString(),
                            r["items"].ToString(),
                            Convert.ToSingle(r["total_amount"]),
                            r["status"].ToString(),
                            r["driver_name"].ToString(),
                            r["dphone"].ToString(),
                            Convert.ToDateTime(r["order_date"])
                        ));
                }
            }
            catch { }
            return list;
        }

        public void UpdateStatus(int orderId, string status)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand("UPDATE orders SET status=@s WHERE id=@id", conn);
                    cmd.Parameters.AddWithValue("@s", status);
                    cmd.Parameters.AddWithValue("@id", orderId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }
    }
}
