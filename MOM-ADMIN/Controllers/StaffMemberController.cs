using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Minutes_Of_Meetings.Helpers;
using Minutes_Of_Meetings.Models;
using System.Data;

namespace Minutes_Of_Meetings.Controllers
{
    public class StaffMemberController : Controller
    {
        private readonly IConfiguration _configuration;
        public StaffMemberController(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        #region GetAll
        public ActionResult<List<StaffMember>> StaffMemberList()
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Index", "Login");

            List<StaffMember> list = new List<StaffMember>();
            using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (SqlCommand cmd = new SqlCommand("PR_MOM_Staff_SelectAll", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userId);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        StaffMember model = new StaffMember();
                        model.StaffID = reader.GetInt32(reader.GetOrdinal("StaffID"));
                        try { model.DepartmentID = reader.GetInt32(reader.GetOrdinal("DepartmentID")); } catch { }
                        model.DepartmentName = reader["DepartmentName"]?.ToString();
                        model.StaffName = reader["StaffName"]?.ToString();
                        model.MobileNo = reader["MobileNo"]?.ToString();
                        model.EmailAddress = reader["EmailAddress"]?.ToString();
                        // model.Remarks = reader["Remarks"]?.ToString();
                        // model.Created = ...

                        list.Add(model);
                    }
                }
            }
            return View(list);
        }
        #endregion

        #region GetByPK
        public IActionResult StaffMemberAddEdit(int? id)
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Index", "Login");

            StaffMember model = new StaffMember();
            LoadDepartmentDropdown();
            LoadStaffDropdown();
            if (id != null)
            {
                using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                using (SqlCommand cmd = new SqlCommand("PR_MOM_Staff_SelectByPK", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StaffID", id);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            model.StaffID = Convert.ToInt32(reader["StaffID"]);
                            model.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                            model.StaffName = reader["StaffName"]?.ToString();
                            model.MobileNo = reader["MobileNo"]?.ToString();
                            model.EmailAddress = reader["EmailAddress"]?.ToString();
                            model.Remarks = reader["Remarks"]?.ToString();
                        }
                    }
                }
            }
            return View(model);
        }
        #endregion

        #region Insert & Update
        [HttpPost]
        public IActionResult Save(StaffMember model)
        {
            if (!ModelState.IsValid)
            {
                LoadDepartmentDropdown();
                LoadStaffDropdown();
                return View("StaffMemberAddEdit", model);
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

                    if (model.StaffID > 0)
                    {
                        cmd.CommandText = "PR_MOM_Staff_Update";
                        cmd.Parameters.AddWithValue("@StaffID", model.StaffID);
                    }
                    else
                    {
                        cmd.CommandText = "PR_MOM_Staff_Insert";
                    }
                    cmd.Parameters.AddWithValue("@StaffName", model.StaffName);
                    cmd.Parameters.AddWithValue("@MobileNo", model.MobileNo);
                    cmd.Parameters.AddWithValue("@EmailAddress", model.EmailAddress);
                    cmd.Parameters.AddWithValue("@Remarks", model.Remarks);
                    cmd.Parameters.AddWithValue("@DepartmentID", model.DepartmentID);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                TempData["Success"] = model.StaffID == 0
                    ? "Staff Member Added Successfully"
                    : "Staff Member Updated Successfully";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                LoadDepartmentDropdown();
                return View("StaffMemberAddEdit", model);
            }

            return RedirectToAction("StaffMemberList");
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
                using (SqlCommand cmd = new SqlCommand("PR_MOM_Staff_Delete", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StaffID", id);
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                TempData["Success"] = "Staff Member Deleted Successfully";
            }
            catch
            {
                TempData["Error"] = "Cannot Delete Staff Member";
            }
            return RedirectToAction("StaffMemberList");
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
                        cmd.CommandText = "PR_MOM_Staff_SelectAll";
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
                            "StaffMember.xlsx"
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

