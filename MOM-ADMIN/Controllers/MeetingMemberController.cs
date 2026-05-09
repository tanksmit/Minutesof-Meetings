using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Minutes_Of_Meetings.Helpers;
using Minutes_Of_Meetings.Models;
using System.Data;

namespace Minutes_Of_Meetings.Controllers
{
    public class MeetingMemberController : Controller
    {
        private readonly IConfiguration _configuration;
        public MeetingMemberController(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        #region GetAll
        public IActionResult MeetingMemberList()
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Index", "Login");

            List<MeetingMember> list = new();

            using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (SqlCommand cmd = new SqlCommand("PR_MOM_MeetingMember_SelectAll", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userId);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new MeetingMember
                        {
                            MeetingMemberID = Convert.ToInt32(reader["MeetingMemberID"]),
                            MeetingDate = Convert.ToDateTime(reader["MeetingDate"]),
                            IsPresent = Convert.ToBoolean(reader["IsPresent"]),
                            Remarks = reader["Remarks"] == DBNull.Value ? null : reader["Remarks"].ToString(),
                            StaffName = reader["StaffName"] == DBNull.Value ? null : reader["StaffName"].ToString()
                        }); 
                    }
                }
            }
            return View(list);
        }
        #endregion

        #region GetByPK
        public IActionResult MeetingMemberAddEdit(int? id)
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Index", "Login");

            MeetingMember model = new();
            if (id != null)
            {
                using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                using (SqlCommand cmd = new SqlCommand("PR_MOM_MeetingMember_SelectByPK", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MeetingMemberID", id);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            model.MeetingMemberID = Convert.ToInt32(reader["MeetingMemberID"]);
                            model.MeetingID = Convert.ToInt32(reader["MeetingID"]);
                            model.StaffID = Convert.ToInt32(reader["StaffID"]);
                            model.IsPresent = Convert.ToBoolean(reader["IsPresent"]);
                            model.Remarks = reader["Remarks"] == DBNull.Value ? "-" : reader["Remarks"].ToString();
                        }
                    }
                }
            }
            LoadStaffDropdown();
            LoadMeetingDropdown();
            return View(model);
        }
        #endregion

        #region Insert & Update
        [HttpPost]
        public IActionResult Save(MeetingMember model)
        {
            if (!ModelState.IsValid)
            {
                LoadStaffDropdown();
                LoadMeetingDropdown();
                return View("MeetingMemberAddEdit", model);
            }
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Index", "Login");

            try
            {
                using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (model.MeetingMemberID == 0)
                    {
                        cmd.CommandText = "PR_MOM_MeetingMember_Insert";
                    }
                    else
                    {
                        cmd.CommandText = "PR_MOM_MeetingMember_Update";
                        cmd.Parameters.AddWithValue("@MeetingMemberID", model.MeetingMemberID);
                    }
                    cmd.Parameters.AddWithValue("@MeetingID", model.MeetingID);
                    cmd.Parameters.AddWithValue("@StaffID", model.StaffID);
                    cmd.Parameters.AddWithValue("@IsPresent", model.IsPresent);
                    cmd.Parameters.AddWithValue("@Remarks",
                        (object?)model.Remarks ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                TempData["Success"] = model.MeetingMemberID == 0
                    ? "Meeting Member Added Successfully"
                    : "Meeting Member Updated Successfully";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("MeetingMemberAddEdit");
            }
            return RedirectToAction("MeetingMemberList");
        }
        #endregion

        #region Delete
        public IActionResult Delete(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Index", "Login");

            try
            {
                using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                using (SqlCommand cmd = new SqlCommand("PR_MOM_MeetingMember_Delete", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MeetingMemberID", id);
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                TempData["Success"] = "Meeting Member Deleted Successfully";
            }
            catch
            {
                TempData["Error"] = "Cannot Delete Meeting Member";
            }
            return RedirectToAction("MeetingMemberList");
        }
        #endregion

        #region DropdownStaff
        private void LoadStaffDropdown()
        {
            List<SelectListItem> staffList = new List<SelectListItem>();
            int? userId = HttpContext.Session.GetInt32("UserID");

            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_Staff_SelectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;
                if(userId != null) cmd.Parameters.AddWithValue("@UserID", userId);
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        staffList.Add(new SelectListItem
                        {
                            Value = reader["StaffID"].ToString(),
                            Text = reader["StaffName"].ToString()
                        });
                    }
                }
            }
            ViewBag.StaffList = staffList;
        }
        #endregion

        #region DropdownMeeting
        private void LoadMeetingDropdown()
        {
            List<SelectListItem> meetingList = new List<SelectListItem>();
            int? userId = HttpContext.Session.GetInt32("UserID");

            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_Meetings_SelectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;
                if(userId != null) cmd.Parameters.AddWithValue("@UserID", userId);
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        meetingList.Add(new SelectListItem
                        {
                            Value = reader["MeetingID"].ToString(),
                            Text = $"Meeting {reader["MeetingID"]} - {reader["MeetingDate"]}" 
                        });
                    }
                }
            }
            ViewBag.MeetingList = meetingList;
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
                        cmd.CommandText = "PR_MOM_MeetingMember_SelectAll";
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

