using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace JobFinder.Models
{
    public partial class EmploymentAd
    {
        public EmploymentAd()
        {
            CustomerJobs = new HashSet<CustomerJobs>();
            EmploymentAdSkills = new HashSet<EmploymentAdSkills>();
        }

        public long EmploymentAdId { get; set; }
        public int JobTitleId { get; set; }
        public int JobTypeId { get; set; }
        public int? PayRangeId { get; set; }
        public int CompanyId { get; set; }
        public int LevelId { get; set; }
        public bool IsHaveExam { get; set; }
        public int? ExamId { get; set; }
        public DateTime CreationDate { get; set; }
        public bool? IsActive { get; set; }
        public string Description { get; set; }

        public virtual Company Company { get; set; }
        public virtual Exam Exam { get; set; }
        public virtual JobTitle JobTitle { get; set; }
        public virtual JobType JobType { get; set; }
        public virtual Level Level { get; set; }
        public virtual PayRange PayRange { get; set; }
        public virtual ICollection<CustomerJobs> CustomerJobs { get; set; }
        public virtual ICollection<EmploymentAdSkills> EmploymentAdSkills { get; set; }
    }
}
