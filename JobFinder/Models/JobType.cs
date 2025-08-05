using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace JobFinder.Models
{
    public partial class JobType
    {
        public JobType()
        {
            EmploymentAd = new HashSet<EmploymentAd>();
        }

        public int JopTypeId { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }

        public virtual ICollection<EmploymentAd> EmploymentAd { get; set; }
    }
}
