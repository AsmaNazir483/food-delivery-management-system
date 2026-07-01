using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace midproject_winform.BL
{
    
        public class Menuitems : ISearchable
        {
            private string name;
            private float price;

            public Menuitems(string name, float price)
            {
                this.name = name;
                this.price = price;
            }

            public string getname() { return name; }
            public float getprice() { return price; }
            public void setname(string n) { this.name = n; }
            public void setprice(float p) { this.price = p; }

            // ✅ Interface implement karo
            public bool MatchesSearch(string keyword)
            {
                return name.ToLower().Contains(keyword.ToLower()) ||
                       price.ToString().Contains(keyword);
            }

            // Sorting
            public static List<Menuitems> SortByPriceDesc(List<Menuitems> list)
            {
                list.Sort((a, b) => b.getprice().CompareTo(a.getprice()));
                return list;
            }

            // Reverse Search
            public static Menuitems SearchByName(List<Menuitems> list, string name)
            {
                foreach (var m in list)
                    if (m.getname().ToLower() == name.ToLower())
                        return m;
                return null;
            }
        }
    }
