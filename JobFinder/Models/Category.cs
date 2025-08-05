using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace JobFinder.Models
{
    public partial class Category
    {
        public Category()
        {
            JobTitle = new HashSet<JobTitle>();
        }

        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public virtual ICollection<JobTitle> JobTitle { get; set; }
    }
}
