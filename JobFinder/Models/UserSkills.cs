namespace JobFinder.Models
{
    public class UserSkills
    {
        public Customer customers { get; set; }
        public CustomerSkills skills { get; set; }

        public SkillsType types {  get; set; }
    }
}
