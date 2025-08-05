using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace JobFinder.Models
{
    public class CustomerProfile
    {
        public Customer customer {  get; set; }
        public CustomerSkills customerSkills {  get; set; }
        public CustomerExperinces customerExperinces { get; set; }
        public ExperinceType experinceType {  get; set; }   
        public SocialMediaLinks socialMediaLinks { get; set; }

        public CustomerBadge customerBadge {  get; set; }   
    }
}
