using System.ComponentModel.DataAnnotations;

namespace Minutes_Of_Meetings.Models
{
    public class DepartmentModel
    {
        public int DepartmentID { get; set; }

        [Required]
        public string DepartmentName { get; set; }

        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Created;

        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Modified;

    }

}
