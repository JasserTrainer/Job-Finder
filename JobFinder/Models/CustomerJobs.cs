using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace JobFinder.Models
{
    public partial class CustomerJobs
    {
        public long CustomerJobsId { get; set; }
        public long? CustomerId { get; set; }
        public long? EmploymentId { get; set; }
        public int? JobApplicationStatusId { get; set; }
        public string Notes { get; set; }
        public DateTime? LastUpdate { get; set; }

        public virtual Customer Customer { get; set; }
        public virtual EmploymentAd Employment { get; set; }
        public virtual JobApplicationStatus JobApplicationStatus { get; set; }
    }
}
