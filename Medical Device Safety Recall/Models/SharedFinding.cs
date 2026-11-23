namespace Medical_Device_Safety_Recall.Models
{
    // Says "this review is shared with this customer".
    // A customer can only open reviews that have a row here for their account.
    public class SharedFinding
    {
        public int Id { get; set; }

        public int RiskReviewId { get; set; }
        public RiskReview RiskReview { get; set; }

        public string CustomerId { get; set; }
        public ApplicationUser Customer { get; set; }

        public DateTime SharedAt { get; set; } = DateTime.Now;
    }
}
