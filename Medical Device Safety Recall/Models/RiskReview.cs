using System.ComponentModel.DataAnnotations;

namespace Medical_Device_Safety_Recall.Models
{
    // A risk review saved by an employee. It is the "findings" folder that holds
    // the selected notices and can be shared with customers.
    public class RiskReview
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        public string Status { get; set; } = "Draft";            // Draft or Final
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Foreign key: the employee who created the review
        public string EmployeeId { get; set; }
        public ApplicationUser Employee { get; set; }

        // One review has many selected notices and many shares
        public List<ReviewNotice> Items { get; set; } = new List<ReviewNotice>();
        public List<SharedFinding> Shares { get; set; } = new List<SharedFinding>();
    }
}
