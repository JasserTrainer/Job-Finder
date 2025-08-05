using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace JobFinder.Models
{
    public partial class CompanyEmployee
    {
        public long CompanyEmployeeId { get; set; }
        public int CompanyId { get; set; }
        public long CustomerId { get; set; }
        public bool IsActive { get; set; }
        public double? Salary { get; set; }
        public DateTime HiringDate { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime LastUpdate { get; set; }

        public virtual Company Company { get; set; }
        public virtual Customer Customer { get; set; }
    }
}
