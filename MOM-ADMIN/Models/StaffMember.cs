using System.ComponentModel.DataAnnotations;

namespace Minutes_Of_Meetings.Models
{
    public class StaffMember
    {
        [Key]
        [Required]
        public int StaffID { get; set; }

        [Required]
        public int DepartmentID {  get; set; }

        public string? DepartmentName { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Staff name is Required")]
        public string StaffName { get; set; }

        [Required]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Enter valid 10 digit mobile number")]
        public string MobileNo { get; set; }

        [Required]
        [EmailAddress]
        //[RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/")]
        public string EmailAddress { get; set; }

        [Required]
        [StringLength(250, ErrorMessage = "Remarks cannot exceed 250 characters.")]
        public string? Remarks { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Created { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Modified { get; set; }
    }
}
