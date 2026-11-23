using System.ComponentModel.DataAnnotations;

namespace Medical_Device_Safety_Recall.Models
{
    // One medical device safety / recall notice (one row of the provided dataset)
    public class Notice
    {
        public int Id { get; set; }                    // primary key

        [Required]
        public string ReferenceNo { get; set; }

        [Required]
        public string Title { get; set; }

        public string DeviceName { get; set; }
        public string Manufacturer { get; set; }
        public string NoticeType { get; set; }         // e.g. Recall, Field Safety Notice
        public string Severity { get; set; }           // e.g. Class I, Class II, Class III
        public string Country { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DatePublished { get; set; }

        public string Description { get; set; }
        public string ActionRequired { get; set; }
    }
}
