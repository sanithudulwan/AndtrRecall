using System.ComponentModel.DataAnnotations;
using Medical_Device_Safety_Recall.Models;

namespace Medical_Device_Safety_Recall.ViewModels
{
    // Data for the customer dashboard (CustomerPortal/Index)
    public class CustomerPortalDashboardViewModel
    {
        public int SharedCount { get; set; }      // findings shared with me
        public int ReviewedCount { get; set; }    // findings I already commented on
        public int NoticeCount { get; set; }      // notices inside my findings
        public int RecallCount { get; set; }      // how many of them are recalls

        public ChartSeries PriorityChart { get; set; } = new ChartSeries();
        public ChartSeries TypeChart { get; set; } = new ChartSeries();

        public List<ReviewShare> RecentFindings { get; set; } = new List<ReviewShare>();
        public List<ReviewNotice> RecentNotices { get; set; } = new List<ReviewNotice>();
    }

    // Data for the customer notices page (CustomerPortal/Notices)
    public class CustomerPortalNoticesViewModel
    {
        public List<ReviewNotice> SafetyNotices { get; set; } = new List<ReviewNotice>();
        public List<ReviewNotice> RecallNotices { get; set; } = new List<ReviewNotice>();
    }

    // The "Share a review" form (FindingSharing/Create)
    public class ShareReviewViewModel
    {
        [Required(ErrorMessage = "Please choose a review.")]
        [Display(Name = "Review")]
        public int ReviewId { get; set; }

        [Required(ErrorMessage = "Please choose a customer.")]
        [Display(Name = "Customer")]
        public string CustomerId { get; set; }

        // Lists for the two dropdowns (filled by the controller, not posted by the form)
        public List<RiskReview> Reviews { get; set; } = new List<RiskReview>();
        public List<ApplicationUser> Customers { get; set; } = new List<ApplicationUser>();
    }
}
