using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace JobFinder.Models
{
    public partial class SocialMediaLinks
    {
        public int SocialMediaLinksId { get; set; }
        public string GitHubLink { get; set; }
        public string FaceBookLink { get; set; }
        public string TwitterLink { get; set; }
        public string WhatsupLink { get; set; }
        public string LinkdeInLink { get; set; }
        public long? CustomerId { get; set; }

        public virtual Customer Customer { get; set; }
    }
}
