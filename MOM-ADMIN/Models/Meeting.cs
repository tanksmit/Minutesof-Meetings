using System;
using System.ComponentModel.DataAnnotations;

namespace Minutes_Of_Meetings.Models
{
    public class Meeting
    {
        [Key]
        public int MeetingID { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Meeting Date")]
        public DateTime MeetingDate { get; set; }

        [Required]
        [Display(Name = "Meeting Venue")]
        public int MeetingVenueID { get; set; }

        [Required]
        [Display(Name = "Meeting Type")]
        public int MeetingTypeID { get; set; }

        public string? MeetingVenueName { get; set; }
        public string? MeetingTypeName { get; set; }
        public string? DepartmentName { get; set; }

        [Required]
        [Display(Name = "Department")]
        public int DepartmentID { get; set; }

        [StringLength(250)]
        [Display(Name = "Meeting Description")]
        public string? MeetingDescription { get; set; }

        [StringLength(250)]
        [Display(Name = "Agenda / Document Path")]
        public string? DocumentPath { get; set; }

        [ScaffoldColumn(false)]
        public DateTime Created { get; set; }

        [ScaffoldColumn(false)]
        public DateTime Modified { get; set; }

        [Display(Name = "Is Cancelled")]
        public bool? IsCancelled { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? CancellationDateTime { get; set; }

        [StringLength(250)]
        public string? CancellationReason { get; set; }

        public string? Description { get; set; }
    }
}
