using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace JobFinder.Models
{
    public class AvailableService
    {
        public Service service { get; set; }
        public Customer customer { get; set; }
        public PayRange payments { get; set; }
        public ServiceType type { get; set; }
        public Login logins { get; set; }
    }
}
