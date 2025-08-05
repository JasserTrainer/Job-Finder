using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace JobFinder.Models
{
    public class CompanyExam
    {
        public EmploymentAd EmploymentAd {  get; set; }
        public JobTitle JobTitle { get;set;  }
        public Level Level {  get; set; }
        public Exam Exam {  get; set; }
    }
}
