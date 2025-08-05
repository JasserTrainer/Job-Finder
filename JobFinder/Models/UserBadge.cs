namespace JobFinder.Models
{
    public class UserBadge
    {
        public Customer customers { get; set; }
        public CustomerBadge skills { get; set; }

        public SkillsBadge types { get; set; }
    }
}
