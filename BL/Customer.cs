using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace midproject_winform.BL
{
    public class Customer : Person, ISearchable
    {
        private string address;
        private List<Order> orders;

        public Customer(string name, string address, string number)
            : base(name, number)
        {
            this.address = address;
            this.orders = new List<Order>();
        }

        public string getaddress() { return address; }
        public string getnumber() { return phone; }
        public void setaddress(string a) { this.address = a; }
        public List<Order> getorders() { return orders; }

        public override string GetInfo()
        {
            return "Customer: " + name +
                   " | Address: " + address +
                   " | Phone: " + phone;
        }

        public override string GetRole()
        {
            return "Customer";
        }

        public bool MatchesSearch(string keyword)
        {
            return name.ToLower().Contains(keyword.ToLower()) ||
                   address.ToLower().Contains(keyword.ToLower()) ||
                   phone.Contains(keyword);
        }

        public static List<Customer> SortByNameDesc(List<Customer> list)
        {
            list.Sort((a, b) => b.getname().CompareTo(a.getname()));
            return list;
        }

        public static Customer SearchByName(List<Customer> list, string name)
        {
            foreach (var c in list)
                if (c.getname().ToLower() == name.ToLower())
                    return c;
            return null;
        }

        public static List<Customer> ReverseSearch(List<Customer> list)
        {
            list.Reverse();
            return list;
        }
    }
}