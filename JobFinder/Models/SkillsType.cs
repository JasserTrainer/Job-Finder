using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace JobFinder.Models
{
    public partial class SkillsType
    {
        public SkillsType()
        {
            CustomerSkills = new HashSet<CustomerSkills>();
        }

        public int SkillsTypeId { get; set; }
        public string Name { get; set; }

        public virtual ICollection<CustomerSkills> CustomerSkills { get; set; }
    }
}
