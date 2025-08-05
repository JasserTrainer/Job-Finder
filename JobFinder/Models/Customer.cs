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
    public partial class Customer
    {
        public Customer()
        {
            Company = new HashSet<Company>();
            CompanyEmployee = new HashSet<CompanyEmployee>();
            CustomerBadge = new HashSet<CustomerBadge>();
            CustomerExam = new HashSet<CustomerExam>();
            CustomerExperinces = new HashSet<CustomerExperinces>();
            CustomerFollowCompany = new HashSet<CustomerFollowCompany>();
            CustomerJobs = new HashSet<CustomerJobs>();
            CustomerQuery = new HashSet<CustomerQuery>();
            CustomerSkills = new HashSet<CustomerSkills>();
            CustomerTakeService = new HashSet<CustomerTakeService>();
            Feeds = new HashSet<Feeds>();
            Login = new HashSet<Login>();
            Post = new HashSet<Post>();
            PostComment = new HashSet<PostComment>();
            PostLike = new HashSet<PostLike>();
            SocialMediaLinks = new HashSet<SocialMediaLinks>();
        }

        public long CustomerId { get; set; }
        public string Name { get; set; }
        public DateTime BirthDate { get; set; }
        public string ProfileImagePath { get; set; }
        public string CvFilePath { get; set; }
        [NotMapped]
        [DisplayName("UploadFile")]
        public IFormFile ImageProfile { get; set; }
        [NotMapped]
        [DisplayName("UploadCv")]
        public IFormFile CvFile { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string Pio { get; set; }
        public string JobTitle { get; set; }
        public bool IsCompanyAdmin { get; set; }
        public DateTime CreateationDate { get; set; }
        public DateTime LastUpdate { get; set; }
        public int? StatusId { get; set; }

        public virtual Status Status { get; set; }
        public virtual ICollection<Company> Company { get; set; }
        public virtual ICollection<CompanyEmployee> CompanyEmployee { get; set; }
        public virtual ICollection<CustomerBadge> CustomerBadge { get; set; }
        public virtual ICollection<CustomerExam> CustomerExam { get; set; }
        public virtual ICollection<CustomerExperinces> CustomerExperinces { get; set; }
        public virtual ICollection<CustomerFollowCompany> CustomerFollowCompany { get; set; }
        public virtual ICollection<CustomerJobs> CustomerJobs { get; set; }
        public virtual ICollection<CustomerQuery> CustomerQuery { get; set; }
        public virtual ICollection<CustomerSkills> CustomerSkills { get; set; }
        public virtual ICollection<CustomerTakeService> CustomerTakeService { get; set; }
        public virtual ICollection<Feeds> Feeds { get; set; }
        public virtual ICollection<Login> Login { get; set; }
        public virtual ICollection<Post> Post { get; set; }
        public virtual ICollection<PostComment> PostComment { get; set; }
        public virtual ICollection<PostLike> PostLike { get; set; }
        public virtual ICollection<SocialMediaLinks> SocialMediaLinks { get; set; }
    }
}
