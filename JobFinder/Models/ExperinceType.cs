using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace JobFinder.Models
{
    public partial class ExperinceType
    {
        public ExperinceType()
        {
            CustomerExperinces = new HashSet<CustomerExperinces>();
        }

        public int ExperinceTypeId { get; set; }
        public string Type { get; set; }

        public virtual ICollection<CustomerExperinces> CustomerExperinces { get; set; }
    }
}
