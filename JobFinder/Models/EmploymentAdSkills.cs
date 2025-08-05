using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace JobFinder.Models
{
    public partial class EmploymentAdSkills
    {
        public int EmploymentAdSkillsId { get; set; }
        public long EmploymentAdId { get; set; }
        public long JobSkillsId { get; set; }

        public virtual EmploymentAd EmploymentAd { get; set; }
        public virtual JobSkills JobSkills { get; set; }
    }
}
