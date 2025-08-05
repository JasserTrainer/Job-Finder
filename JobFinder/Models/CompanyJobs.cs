using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace JobFinder.Models
{
    public class CompanyJobs
    {
        public Company company { get; set; }
        public EmploymentAd JobAds { get; set; }
        public PayRange payments { get; set; }
        public Level level { get; set; }
        public JobType type { get; set; }
        public JobTitle titles { get; set; }
    }
}
