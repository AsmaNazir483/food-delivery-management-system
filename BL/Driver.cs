using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace midproject_winform.BL
{
    public class Driver : Person, ISearchable
    {
        private string vehregister;
        private bool isavialable;

        public Driver(string name, string vehregister)
            : base(name, "")
        {
            this.vehregister = vehregister;
            this.isavialable = true;
        }

        public string getvehregister() { return vehregister; }
        public bool getavailability() { return isavialable; }
        public bool getisavailability() { return isavialable; }

        public void acceptorder() { this.isavialable = false; }
        public void completeorder() { this.isavialable = true; }

        public override string GetInfo()
        {
            return "Driver: " + name +
                   " | Vehicle: " + vehregister +
                   " | Available: " + isavialable;
        }

        public override string GetRole()
        {
            return "Driver";
        }

        public bool MatchesSearch(string keyword)
        {
            return name.ToLower().Contains(keyword.ToLower()) ||
                   vehregister.ToLower().Contains(keyword.ToLower());
        }

        public static List<Driver> SortByNameDesc(List<Driver> list)
        {
            list.Sort((a, b) => b.getname().CompareTo(a.getname()));
            return list;
        }

        public static Driver SearchByName(List<Driver> list, string name)
        {
            foreach (var d in list)
                if (d.getname().ToLower() == name.ToLower())
                    return d;
            return null;
        }

        public static List<Driver> ReverseSearch(List<Driver> list)
        {
            list.Reverse();
            return list;
        }
    }
}