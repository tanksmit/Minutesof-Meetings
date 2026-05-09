using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Minutes_Of_Meetings.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _configuration;
        public HomeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Index", "Login");

            int departmentCount = 0;
            int meetingCount = 0;
            int staffCount = 0;
            int meetingTypeCount = 0;

            using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                conn.Open();

                // Department Count
                SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM dbo.MOM_Department", conn);
                departmentCount = Convert.ToInt32(cmd1.ExecuteScalar());

                // Meeting Count (FIXED)
                SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM dbo.MOM_Meetings", conn);
                meetingCount = Convert.ToInt32(cmd2.ExecuteScalar());

                // Staff Count (FIXED)
                SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM dbo.MOM_Staff", conn);
                staffCount = Convert.ToInt32(cmd3.ExecuteScalar());

                // MeetingType Count
                SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM dbo.MOM_MeetingType", conn);
                meetingTypeCount = Convert.ToInt32(cmd4.ExecuteScalar());

            }

            ViewBag.DepartmentCount = departmentCount;
            ViewBag.MeetingCount = meetingCount;
            ViewBag.StaffCount = staffCount;
            ViewBag.MeetingTypeCount = meetingTypeCount;

            return View();
        }
    }
}
