using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace JobFinder.Models
{
    public partial class Service
    {
        public Service()
        {
            CustomerTakeService = new HashSet<CustomerTakeService>();
        }

        public int ServiceId { get; set; }
        public int? ServiceTypeId { get; set; }
        public string Description { get; set; }
        public int? PayRangeId { get; set; }
        public long? CustomerId { get; set; }

        public virtual PayRange PayRange { get; set; }
        public virtual ServiceType ServiceType { get; set; }
        public virtual ICollection<CustomerTakeService> CustomerTakeService { get; set; }
    }
}
