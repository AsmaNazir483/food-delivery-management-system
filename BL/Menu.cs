using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace midproject_winform.BL
{


    public class Menu
    {
        private List<Menuitems> items = new List<Menuitems>();

        // ✅ Overload 1 — naam aur price pass karo
        public void AddItem(string name, float price)
        {
            items.Add(new Menuitems(name, price));
        }

        // ✅ Overload 2 — Menuitems object pass karo
        public void AddItem(Menuitems item)
        {
            items.Add(item);
        }

        // ✅ Overload 3 — List of items pass karo
        public void AddItem(List<Menuitems> newItems)
        {
            foreach (var item in newItems)
                items.Add(item);
        }

        public List<Menuitems> GetItems() { return items; }

        public List<Menuitems> GetItemsReversed()
        {
            List<Menuitems> reversed = new List<Menuitems>(items);
            reversed.Reverse();
            return reversed;
        }

        public Menuitems SearchByPrice(float price)
        {
            foreach (var item in items)
                if (item.getprice() == price)
                    return item;
            return null;
        }

        public Menuitems SearchByName(string name)
        {
            foreach (var item in items)
                if (item.getname().ToLower() == name.ToLower())
                    return item;
            return null;
        }
    }
}
