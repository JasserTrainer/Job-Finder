using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace JobFinder.Models
{
    public partial class CustomerExperinces
    {
        public int CustomerExperincesId { get; set; }
        public int? StartAt { get; set; }
        public int? EndAt { get; set; }
        public string Title { get; set; }
        public string Orgnaization { get; set; }
        public string City { get; set; }
        public string Description { get; set; }
        public long? CustomerId { get; set; }
        public int? ExperinceTypeId { get; set; }

        public virtual Customer Customer { get; set; }
        public virtual ExperinceType ExperinceType { get; set; }
    }
}
