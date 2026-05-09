using Microsoft.AspNetCore.Mvc;
using Minutes_Of_Meetings.Models;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Minutes_Of_Meetings.Controllers
{
    public class LoginController : Controller
    {
        private readonly IConfiguration _configuration;

        public LoginController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        #region Login GET
        [HttpGet]
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UserName") != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(new Login());
        }
        #endregion

        #region Login POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(Login model)
        {
            if (ModelState.IsValid)
            {
                bool isValidUser = false;

                using (var sqlConnection = new SqlConnection(
                    _configuration.GetConnectionString("DefaultConnection")))
                using (var sqlCommand = sqlConnection.CreateCommand())
                {
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    sqlCommand.CommandText = "PR_User_Login";
                    sqlCommand.Parameters.AddWithValue("@UserName", model.UserName);
                    sqlCommand.Parameters.AddWithValue("@UserPassword", model.UserPassword);

                    sqlConnection.Open();
                    using (var reader = sqlCommand.ExecuteReader())
                    {
                        if (reader.HasRows && reader.Read())
                        {
                            isValidUser = true;
                            HttpContext.Session.SetString("UserName", reader["UserName"].ToString());
                            HttpContext.Session.SetInt32("UserID", Convert.ToInt32(reader["UserID"]));
                        }
                    }
                }

                if (isValidUser)
                {
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid username or password.");
                }
            }
            return View(model);
        }
        #endregion

        #region Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
        #endregion
    }
}