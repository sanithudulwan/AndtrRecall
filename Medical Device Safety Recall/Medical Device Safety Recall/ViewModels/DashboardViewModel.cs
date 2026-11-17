using Medical_Device_Safety_Recall.Models;

namespace Medical_Device_Safety_Recall.ViewModels
{
    // Everything the Admin / Employee dashboard needs. The view shows the parts that match the role.
    public class DashboardViewModel
    {
        public string Role { get; set; }

        // Big numbers
        public int EmployeeCount { get; set; }
        public int CustomerCount { get; set; }
        public int NoticeCount { get; set; }
        public int ReviewCount { get; set; }
        public int SelectedCount { get; set; }
        public int SharedCount { get; set; }
        public int CommentCount { get; set; }

        // Charts
        public ChartSeries RoleChart { get; set; } = new ChartSeries();
        public ChartSeries SeverityChart { get; set; } = new ChartSeries();
        public ChartSeries ManufacturerChart { get; set; } = new ChartSeries();
        public ChartSeries MonthlyChart { get; set; } = new ChartSeries();
        public ChartSeries PriorityChart { get; set; } = new ChartSeries();

        // Lists
        public List<RiskReview> RecentReviews { get; set; } = new List<RiskReview>();
        public List<ApplicationUser> FirstUsers { get; set; } = new List<ApplicationUser>();
        public List<Comment> LatestComments { get; set; } = new List<Comment>();
    }
}
