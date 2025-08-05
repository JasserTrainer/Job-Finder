using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace JobFinder.Models
{
    public partial class Company
    {
        public Company()
        {
            CompanyEmployee = new HashSet<CompanyEmployee>();
            CustomerFollowCompany = new HashSet<CustomerFollowCompany>();
            CustomerQuery = new HashSet<CustomerQuery>();
            EmploymentAd = new HashSet<EmploymentAd>();
        }

        public int CompanyId { get; set; }
        public string Name { get; set; }
        public string ProfileImage { get; set; }
        public string Pio { get; set; }
        public string PreviewVideoPath { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string YearFounded { get; set; }
        public long AdminId { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime LastUpdate { get; set; }
        [NotMapped]
        [DisplayName("UploadFile")]
        public IFormFile ImageProfile { get; set; }
        [NotMapped]
        [DisplayName("Upload Video")]
        public IFormFile VideoPreview { get; set; }
        public virtual Customer Admin { get; set; }
        public virtual ICollection<CompanyEmployee> CompanyEmployee { get; set; }
        public virtual ICollection<CustomerFollowCompany> CustomerFollowCompany { get; set; }
        public virtual ICollection<CustomerQuery> CustomerQuery { get; set; }
        public virtual ICollection<EmploymentAd> EmploymentAd { get; set; }
    }
}
