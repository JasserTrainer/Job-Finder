using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace JobFinder.Models
{
    public class CompanyQueryMassages
    {
        public CustomerQuery CustomerQuery {  get; set; }
        public Customer Customer {  get; set; } 
        public Company Company {  get; set; }  
        
        public Login login {  get; set; }
    }
}
