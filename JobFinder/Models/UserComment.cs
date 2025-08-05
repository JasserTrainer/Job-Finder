
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace JobFinder.Models
{
    public class UserComment
    {
        public Customer customers { get; set; }
        public PostComment comments { get; set; }
    }
}
