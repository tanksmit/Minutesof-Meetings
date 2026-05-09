using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Minutes_Of_Meetings.Helpers;
using Minutes_Of_Meetings.Models;
using System.Data;

namespace Minutes_Of_Meetings.Controllers
{
    public class MeetingTypeController : Controller
    {
        private readonly IConfiguration _configuration;
        public MeetingTypeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        #region GetAll
        public IActionResult MeetingTypeList()
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Index", "Login");

            List<MeetingType> list = new();
            using SqlConnection con = new(_configuration.GetConnectionString("DefaultConnection"));
            using SqlCommand cmd = new("PR_MOM_MeetingType_SelectAll", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", userId);
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new MeetingType
                {
                    MeetingTypeID = Convert.ToInt32(reader["MeetingTypeID"]),
                    MeetingTypeName = reader["MeetingTypeName"].ToString(),
                    Remarks = reader["Remarks"].ToString(),

                    Created = reader.GetSafeDateTime("Created", DateTime.MinValue),
                    Modified = reader.GetSafeDateTime("Modified", DateTime.MinValue)

                });
            }
            return View(list);
        }
        #endregion

        #region GetByPK
        public IActionResult MeetingTypeAddEdit(int? id)
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Index", "Login");

            MeetingType model = new();
            if (id != null)
            {
                using SqlConnection con = new(_configuration.GetConnectionString("DefaultConnection"));
                using SqlCommand cmd = new("PR_MOM_MeetingType_SelectByPK", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MeetingTypeID", id);
                cmd.Parameters.AddWithValue("@UserID", userId);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    model.MeetingTypeID = Convert.ToInt32(reader["MeetingTypeID"]);
                    model.MeetingTypeName = reader["MeetingTypeName"].ToString();
                    model.Remarks = reader["Remarks"].ToString();
                }
            }
            return View(model);
        }
        #endregion

        #region Insert & Update
        [HttpPost]
        public IActionResult Save(MeetingType model)
        {
            if (!ModelState.IsValid)
            {
                return View("MeetingTypeAddEdit", model);
            }
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Index", "Login");

            try
            {
                using SqlConnection con = new(_configuration.GetConnectionString("DefaultConnection"));
                using SqlCommand cmd = new();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                if (model.MeetingTypeID == 0)
                {
                    cmd.CommandText = "PR_MOM_MeetingType_Insert";
                }
                else
                {
                    cmd.CommandText = "PR_MOM_MeetingType_Update";
                    cmd.Parameters.AddWithValue("@MeetingTypeID", model.MeetingTypeID);
                }
                cmd.Parameters.AddWithValue("@MeetingTypeName", model.MeetingTypeName);
                cmd.Parameters.AddWithValue("@Remarks", model.Remarks);
                cmd.Parameters.AddWithValue("@UserID", userId);
                con.Open();
                cmd.ExecuteNonQuery();
                TempData["SuccessMessage"] = model.MeetingTypeID == 0
                    ? "Meeting Type Added Successfully"
                    : "Meeting Type Updated Successfully";
            }
            catch (SqlException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction("MeetingTypeAddEdit");
            }
            return RedirectToAction("MeetingTypeList");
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
                using SqlCommand cmd = new("PR_MOM_MeetingType_Delete", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MeetingTypeID", id);
                cmd.Parameters.AddWithValue("@UserID", userId);
                con.Open();
                cmd.ExecuteNonQuery();
                TempData["SuccessMessage"] = "Meeting Type Deleted Successfully";
            }
            catch (SqlException)
            {
                TempData["ErrorMessage"] = "Cannot delete because it is used in Meetings.";
            }
            return RedirectToAction("MeetingTypeList");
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
                        cmd.CommandText = "PR_MOM_MeetingType_SelectAll";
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
                            "MeetingType.xlsx"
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

