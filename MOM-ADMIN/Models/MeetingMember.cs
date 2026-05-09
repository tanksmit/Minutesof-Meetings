using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Minutes_Of_Meetings.Models
{
    public class MeetingMember
    {
        [Key]
        public int MeetingMemberID { get; set; }

        // Foreign Keys
        [Required(ErrorMessage = "Meeting is required")]
        public int MeetingID { get; set; }


        [Required(ErrorMessage = "Staff is required")]
        public int StaffID { get; set; }

        [NotMapped]
        public DateTime MeetingDate { get; set; }

        [NotMapped]
        public string? StaffName { get; set; }

        [Required(ErrorMessage = "Please select attendance status")]
        public bool IsPresent { get; set; }

        [StringLength(250, ErrorMessage = "Remarks cannot exceed 250 characters")]
        public string? Remarks { get; set; }

        [ScaffoldColumn(false)]
        public DateTime Created { get; set; }

        [ScaffoldColumn(false)]
        public DateTime Modified { get; set; }
    }
}
