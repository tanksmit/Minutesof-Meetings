using System.ComponentModel.DataAnnotations;

namespace Minutes_Of_Meetings.Models
{
    public class MeetingType
    {
        [Key]
        public int MeetingTypeID { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Meeting type name cannot exceed 100 characters.")]
        public string MeetingTypeName { get; set; }

        [Required]
        [StringLength(250, ErrorMessage = "Remarks cannot exceed 250 characters.")]
        public string Remarks {  get; set; }

        [DataType(DataType.Date)]
        public DateTime Created { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Modified { get; set; }
    }
}
