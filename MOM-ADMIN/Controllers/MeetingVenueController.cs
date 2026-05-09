using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Minutes_Of_Meetings.Helpers;
using Minutes_Of_Meetings.Models;
using System.Data;

namespace Minutes_Of_Meetings.Controllers
{
    public class MeetingVenueController : Controller
    {
        private readonly IConfiguration _configuration;
        public MeetingVenueController(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        #region GetAll
        public IActionResult MeetingVenueList()
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Index", "Login");

            List<MeetingVenue> list = new();
            using SqlConnection con = new(_configuration.GetConnectionString("DefaultConnection"));
            using SqlCommand cmd = new("PR_MOM_MeetingVenue_SelectAll", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", userId);
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new MeetingVenue
                {
                    MeetingVenueID = Convert.ToInt32(reader["MeetingVenueID"]),
                    MeetingVenueName = reader["MeetingVenueName"].ToString(),
                    Created = reader.GetSafeDateTime("Created", DateTime.MinValue),
                    Modified = reader.GetSafeDateTime("Modified", DateTime.MinValue)
                });
            }
            return View(list);
        }
        #endregion

        #region GetByPK
        public IActionResult MeetingVenueAddEdit(int? id)
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Index", "Login");

            MeetingVenue model = new();
            if (id != null)
            {
                using SqlConnection con = new(_configuration.GetConnectionString("DefaultConnection"));
                using SqlCommand cmd = new("PR_MOM_MeetingVenue_SelectByPK", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MeetingVenueID", id);
                cmd.Parameters.AddWithValue("@UserID", userId);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    model.MeetingVenueID = Convert.ToInt32(reader["MeetingVenueID"]);
                    model.MeetingVenueName = reader["MeetingVenueName"].ToString();
                }
            }
            return View(model);
        }
        #endregion

        #region Insert & Update
        [HttpPost]
        public IActionResult Save(MeetingVenue model)
        {
            if (!ModelState.IsValid)
            {
                return View("MeetingVenueAddEdit", model);
            }
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Index", "Login");

            try
            {
                using SqlConnection con = new(_configuration.GetConnectionString("DefaultConnection"));
                using SqlCommand cmd = new();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                if (model.MeetingVenueID == 0)
                {
                    cmd.CommandText = "PR_MOM_MeetingVenue_Insert";
                }
                else
                {
                    cmd.CommandText = "PR_MOM_MeetingVenue_Update";
                    cmd.Parameters.AddWithValue("@MeetingVenueID", model.MeetingVenueID);
                }
                cmd.Parameters.AddWithValue("@MeetingVenueName", model.MeetingVenueName);
                cmd.Parameters.AddWithValue("@UserID", userId);
                con.Open();
                cmd.ExecuteNonQuery();

                TempData["SuccessMessage"] = model.MeetingVenueID == 0
                    ? "Meeting Venue Added Successfully"
                    : "Meeting Venue Updated Successfully";
            }
            catch (SqlException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction("MeetingVenueAddEdit");
            }
            return RedirectToAction("MeetingVenueList");
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Index", "Login");

            try
            {
                using SqlConnection con = new(_configuration.GetConnectionString("DefaultConnection"));
                using SqlCommand cmd = new("PR_MOM_MeetingVenue_Delete", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MeetingVenueID", id);
                cmd.Parameters.AddWithValue("@UserID", userId);
                con.Open();
                cmd.ExecuteNonQuery();
                TempData["SuccessMessage"] = "Meeting Venue Deleted Successfully";
            }
            catch (SqlException)
            {
                TempData["ErrorMessage"] = "Cannot delete this Meeting Venue.";
            }
            return RedirectToAction("MeetingVenueList");
        }
        #endregion

        #region Excel
        public IActionResult ExportToExcel()
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Index", "Login");

            try
            {
                DataTable dt = new DataTable();


                using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    conn.Open();

                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "PR_MOM_MeetingVenue_SelectAll";
                        cmd.Parameters.AddWithValue("@UserID", userId);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            dt.Load(dr);
                        }
                    }
                }

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("States");

                    // Header row
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        worksheet.Cell(1, i + 1).Value = dt.Columns[i].ColumnName;
                        worksheet.Cell(1, i + 1).Style.Font.Bold = true;
                    }

                    // Data rows
                    for (int row = 0; row < dt.Rows.Count; row++)
                    {
                        for (int col = 0; col < dt.Columns.Count; col++)
                        {
                            worksheet.Cell(row + 2, col + 1).Value = dt.Rows[row][col]?.ToString();
                        }
                    }

                    worksheet.Columns().AdjustToContents();

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        var content = stream.ToArray();

                        return File(
                            content,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            "MeetingMember.xlsx"
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error exporting data: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        #endregion
    }
}

