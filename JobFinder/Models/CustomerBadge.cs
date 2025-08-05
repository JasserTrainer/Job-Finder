using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace JobFinder.Models
{
    public partial class CustomerBadge
    {
        public int CustomerBadgeId { get; set; }
        public long? CustomerId { get; set; }
        public int? SkillsBadgeId { get; set; }

        public virtual Customer Customer { get; set; }
        public virtual SkillsBadge SkillsBadge { get; set; }
    }
}
