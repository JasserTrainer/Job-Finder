using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace JobFinder.Models
{
    public partial class Login
    {
        public long LoginId { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public long CustomerId { get; set; }
        public int RoleTypeId { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime LastUpdate { get; set; }

        public virtual Customer Customer { get; set; }
        public virtual RoleType RoleType { get; set; }
    }
}
