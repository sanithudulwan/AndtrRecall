namespace Medical_Device_Safety_Recall.Models
{
    // A notice that an employee selected for a risk review (link between RiskReview and Notice)
    public class ReviewNotice
    {
        public int Id { get; set; }

        public int RiskReviewId { get; set; }
        public RiskReview RiskReview { get; set; }

        public int NoticeId { get; set; }
        public Notice Notice { get; set; }

        public string Priority { get; set; } = "Medium";         // Low, Medium or High

        // Comments written about this notice (by the employee and by the customer)
        public List<Comment> Comments { get; set; } = new List<Comment>();
    }
}
