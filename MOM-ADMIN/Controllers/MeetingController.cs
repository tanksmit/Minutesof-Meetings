using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Minutes_Of_Meetings.Helpers;
using Minutes_Of_Meetings.Models;
using System.Data;

namespace Minutes_Of_Meetings.Controllers
{
    public class MeetingController : Controller
    {
        private readonly IConfiguration _configuration;
        public MeetingController(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        #region GetAll
        public IActionResult MeetingList()
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Index", "Login");

            List<Meeting> list = new List<Meeting>();

            SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conn;
            cmd.CommandText = "PR_MOM_Meetings_SelectAll";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", userId);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Meeting model = new Meeting();
                model.MeetingID = Convert.ToInt32(reader["MeetingID"]);
                model.MeetingDate = Convert.ToDateTime(reader["MeetingDate"]);
                model.MeetingVenueName = reader["MeetingVenueName"].ToString();
                model.MeetingTypeName = reader["MeetingTypeName"].ToString();
                model.DepartmentName = reader["DepartmentName"].ToString();
                model.MeetingDescription = reader["MeetingDescription"].ToString();
                model.Created = reader.GetSafeDateTime("Created", DateTime.MinValue);

                list.Add(model);
            }

            reader.Close();
            conn.Close();
            return View(list);
        }
        #endregion

        #region getbypk
        public IActionResult MeetingAddEdit(int? id)
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Index", "Login");

            Meeting model = new Meeting();

            using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                conn.Open();
                if (id > 0)
                {
                    SqlCommand cmd = new SqlCommand("PR_MOM_Meetings_SelectByPK", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MeetingID", id);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        model.MeetingID = Convert.ToInt32(reader["MeetingID"]);
                        model.MeetingDate = Convert.ToDateTime(reader["MeetingDate"]);
                        model.MeetingVenueID = Convert.ToInt32(reader["MeetingVenueID"]);
                        model.MeetingTypeID = Convert.ToInt32(reader["MeetingTypeID"]);
                        model.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                        model.MeetingDescription = reader["MeetingDescription"].ToString();
                        model.DocumentPath = reader["DocumentPath"].ToString();
                    }
                    reader.Close();
                }
                conn.Close();
            }
            LoadVenueDropdown();
            LoadTypeDropdown();
            LoadDepartmentDropdown();
            return View(model);
        }
        #endregion

        #region Insert & Delete
        [HttpPost]
        public IActionResult Save(Meeting model)
        {
            if (!ModelState.IsValid)
            {
                LoadVenueDropdown();
                LoadTypeDropdown();
                LoadDepartmentDropdown();
                return View("MeetingAddEdit", model);
            }
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Index", "Login");

            try
            {
                using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (model.MeetingID == 0)
                    {
                        cmd.CommandText = "PR_MOM_Meetings_Insert";
                    }
                    else
                    {
                        cmd.CommandText = "PR_MOM_Meetings_Update";
                        cmd.Parameters.AddWithValue("@MeetingID", model.MeetingID);
                    }

                    cmd.Parameters.AddWithValue("@MeetingDate", model.MeetingDate);
                    cmd.Parameters.AddWithValue("@MeetingVenueID", model.MeetingVenueID);
                    cmd.Parameters.AddWithValue("@MeetingTypeID", model.MeetingTypeID);
                    cmd.Parameters.AddWithValue("@DepartmentID", model.DepartmentID);
                    cmd.Parameters.AddWithValue("@MeetingDescription",
                        (object?)model.MeetingDescription ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DocumentPath",
                        (object?)model.DocumentPath ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                TempData["Success"] = model.MeetingID == 0
                    ? "Meeting Added Successfully"
                    : "Meeting Updated Successfully";
            }
            catch (SqlException ex)
            {
                TempData["Error"] = ex.Message;
                
                LoadVenueDropdown();
                LoadTypeDropdown();
                LoadDepartmentDropdown();
                
                return View("MeetingAddEdit", model);
            }
            return RedirectToAction("MeetingList");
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
                SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "PR_MOM_Meetings_Delete";
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter p = new SqlParameter();
                p.ParameterName = "@MeetingID";
                p.SqlDbType = SqlDbType.Int;
                p.Value = id;
                cmd.Parameters.Add(p);
                cmd.Parameters.AddWithValue("@UserID", userId);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                TempData["Success"] = "Meeting Deleted Successfully";
            }
            catch (SqlException)
            {
                TempData["Error"] = "Cannot Delete Meeting";
            }

            return RedirectToAction("MeetingList");
        }
        #endregion

        #region DropdownVenue
        private void LoadVenueDropdown()
        {
            List<SelectListItem> venueList = new List<SelectListItem>();
            int? userId = HttpContext.Session.GetInt32("UserID");

            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingVenue_SelectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;
                if(userId != null) cmd.Parameters.AddWithValue("@UserID", userId);
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        venueList.Add(new SelectListItem
                        {
                            Value = reader["MeetingVenueID"].ToString(),
                            Text = reader["MeetingVenueName"].ToString()
                        });
                    }
                }
            }
            ViewBag.VenueList = venueList;
        }
        #endregion

        #region DropdownType
        private void LoadTypeDropdown()
        {
            List<SelectListItem> typeList = new List<SelectListItem>();
            int? userId = HttpContext.Session.GetInt32("UserID");

            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingType_SelectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;
                if(userId != null) cmd.Parameters.AddWithValue("@UserID", userId);
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        typeList.Add(new SelectListItem
                        {
                            Value = reader["MeetingTypeID"].ToString(),
                            Text = reader["MeetingTypeName"].ToString()
                        });
                    }
                }
            }
            ViewBag.TypeList = typeList;
        }
        #endregion

        #region DropdownDepartment
        private void LoadDepartmentDropdown()
        {
            List<SelectListItem> departmentList = new List<SelectListItem>();
            int? userId = HttpContext.Session.GetInt32("UserID");

            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_Department_SelectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;
                if(userId != null) cmd.Parameters.AddWithValue("@UserID", userId);
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        departmentList.Add(new SelectListItem
                        {
                            Value = reader["DepartmentID"].ToString(),
                            Text = reader["DepartmentName"].ToString()
                        });
                    }
                }
            }
            ViewBag.DepartmentList = departmentList;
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
                        cmd.CommandText = "PR_MOM_Meetings_SelectAll";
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
                            "MeetingsList.xlsx"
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

