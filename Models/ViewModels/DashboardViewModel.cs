using System.Collections.Generic;

namespace Portfolio.Models.ViewModels
{
    public class PortfolioViewModel
    {
        public ProfileSettings Profile { get; set; }
        public List<Project> Projects { get; set; }
        public List<Skill> Skills { get; set; }
        public List<Experience> Experiences { get; set; }
    }

    public class DashboardViewModel
    {
        public int TotalProjects { get; set; }
        public int UnreadMessages { get; set; }
        public int ActiveSkills { get; set; }
        public bool AvailabilityStatus { get; set; }
        public List<ContactMessage> RecentMessages { get; set; }
    }
}