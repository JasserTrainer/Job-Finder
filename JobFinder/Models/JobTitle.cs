using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace JobFinder.Models
{
    public partial class JobTitle
    {
        public JobTitle()
        {
            EmploymentAd = new HashSet<EmploymentAd>();
        }

        public int JobTitleId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int? CategoryId { get; set; }

        public virtual Category Category { get; set; }
        public virtual ICollection<EmploymentAd> EmploymentAd { get; set; }
    }
}
