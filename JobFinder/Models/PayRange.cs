using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace JobFinder.Models
{
    public partial class PayRange
    {
        public PayRange()
        {
            EmploymentAd = new HashSet<EmploymentAd>();
            Service = new HashSet<Service>();
        }

        public int PayRangeId { get; set; }
        public double Minumum { get; set; }
        public double Maximum { get; set; }

        public virtual ICollection<EmploymentAd> EmploymentAd { get; set; }
        public virtual ICollection<Service> Service { get; set; }
    }
}
