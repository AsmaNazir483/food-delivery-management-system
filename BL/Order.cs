using System;
using System.Collections.Generic;

namespace midproject_winform.BL
{
    public class Order
    {
        private int orderId;
        private string customerName;
        private string restaurantName;
        private string items;
        private float totalAmount;
        private string status;
        private string driverName;
        private string driverPhone;
        private DateTime orderDate;

        public Order(int orderId, string customerName, string restaurantName, string items, float totalAmount, string status, string driverName, string driverPhone, DateTime orderDate)
        {
            this.orderId = orderId;
            this.customerName = customerName;
            this.restaurantName = restaurantName;
            this.items = items;
            this.totalAmount = totalAmount;
            this.status = status;
            this.driverName = driverName;
            this.driverPhone = driverPhone;
            this.orderDate = orderDate;
        }

        public int getOrderId() { return orderId; }
        public string getCustomerName() { return customerName; }
        public string getRestaurantName() { return restaurantName; }
        public string getItems() { return items; }
        public float getTotalAmount() { return totalAmount; }
        public string getStatus() { return status; }
        public void setStatus(string s) { this.status = s; }
        public string getDriverName() { return driverName; }
        public string getDriverPhone() { return driverPhone; }
        public DateTime getOrderDate() { return orderDate; }
    }
}
