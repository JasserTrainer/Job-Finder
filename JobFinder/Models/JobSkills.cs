using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace JobFinder.Models
{
    public partial class JobSkills
    {
        public JobSkills()
        {
            EmploymentAdSkills = new HashSet<EmploymentAdSkills>();
        }

        public long JobSkillsId { get; set; }
        public string SkillsTitle { get; set; }

        public virtual ICollection<EmploymentAdSkills> EmploymentAdSkills { get; set; }
    }
}
