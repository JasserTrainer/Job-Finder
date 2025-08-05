using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace JobFinder.Models
{
    public partial class Exam
    {
        public Exam()
        {
            EmploymentAd = new HashSet<EmploymentAd>();
            Options = new HashSet<Options>();
        }

        public int ExamId { get; set; }
        public string Title { get; set; }
        public string Notes { get; set; }
        public int? PassMark { get; set; }
        public int Time { get; set; }
        public int QuestionSum { get; set; }

        public virtual CustomerExam CustomerExam { get; set; }
        public virtual ICollection<EmploymentAd> EmploymentAd { get; set; }
        public virtual ICollection<Options> Options { get; set; }
    }
}
