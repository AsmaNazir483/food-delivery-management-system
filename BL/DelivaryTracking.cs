using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace midproject_winform.BL
{
    public class DelivaryTracking
    {
        private string orderstatus;
        private string EstimatedETA;

        // Default constructor
        public DelivaryTracking()
        {
            orderstatus = "Pending";
            EstimatedETA = "30 mins";
        }

        // Parameterized constructor
        public DelivaryTracking(string orderstatus, string EstimatedETA)
        {
            this.orderstatus = orderstatus;
            this.EstimatedETA = EstimatedETA;
        }

        public string getstatus() { return orderstatus; }
        public string getEstimatedETA() { return EstimatedETA; }

        // ✅ Overload 1 — sirf status update karo
        public void setstatus(string status)
        {
            this.orderstatus = status;
        }

        // ✅ Overload 2 — status aur ETA dono update karo
        public void setstatus(string status, string eta)
        {
            this.orderstatus = status;
            this.EstimatedETA = eta;
        }

        // ✅ Overload 3 — int minutes pass karo ETA ke liye
        public void setstatus(string status, int minutes)
        {
            this.orderstatus = status;
            this.EstimatedETA = minutes + " mins";
        }
    }
    }
