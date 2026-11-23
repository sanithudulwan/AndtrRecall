namespace Medical_Device_Safety_Recall.Models
{
    // A comment on one selected notice
    public class Comment
    {
        public int Id { get; set; }

        public int ReviewNoticeId { get; set; }
        public ReviewNotice ReviewNotice { get; set; }

        public string AuthorId { get; set; }
        public ApplicationUser Author { get; set; }

        public string Text { get; set; }
        public bool IsCustomerComment { get; set; }              // false = company comment
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
