using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace JobFinder.Models
{
    public partial class JobApplicationStatus
    {
        public JobApplicationStatus()
        {
            CustomerJobs = new HashSet<CustomerJobs>();
        }

        public int JobApplicationStatusId { get; set; }
        public string Title { get; set; }

        public virtual ICollection<CustomerJobs> CustomerJobs { get; set; }
    }
}
