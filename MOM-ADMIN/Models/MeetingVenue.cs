using System.ComponentModel.DataAnnotations;

namespace Minutes_Of_Meetings.Models
{
    public class MeetingVenue
    {
        [Key]
       
        public int MeetingVenueID { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Meetingvenue cannot exceed 100 characters.")]
        public string MeetingVenueName { get; set; }

        
        [DataType(DataType.Date)]
        public DateTime Created {  get; set; }

        
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Modified { get; set; }
    }
}
