using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace JobFinder.Models
{
    public class JobApps
    {
        public Company companys { get; set; }
        public EmploymentAd JobAds { get; set; }
        public Customer customers { get; set; }
        public JobApplicationStatus status { get; set; }
        public CustomerJobs applications{ get; set; }
        public JobTitle titles { get; set; }
    }
}
