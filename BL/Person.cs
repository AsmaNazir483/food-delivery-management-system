using System;

namespace midproject_winform.BL
{
    public abstract class Person
    {
        protected string name;
        protected string phone;

        public Person(string name, string phone)
        {
            this.name = name;
            this.phone = phone;
        }

        public string getname() { return name; }
        public string getphone() { return phone; }
        public void setname(string n) { this.name = n; }
        public void setphone(string p) { this.phone = p; }

        public abstract string GetInfo();
        public abstract string GetRole();
    }
}
