using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace InsuranceManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["InsuranceDB"].ConnectionString;

        // ================= REGISTER =================

        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(
            string FullName,
            string Email,
            string Password,
            string ConfirmPassword,
            string MobileNo,
            string Address)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(FullName))
                {
                    ViewBag.Error = "Full Name is required";
                    return View();
                }

                if (string.IsNullOrWhiteSpace(Email))
                {
                    ViewBag.Error = "Email is required";
                    return View();
                }

                if (string.IsNullOrWhiteSpace(Password))
                {
                    ViewBag.Error = "Password is required";
                    return View();
                }

                if (Password != ConfirmPassword)
                {
                    ViewBag.Error = "Passwords do not match";
                    return View();
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    // Check email already exists
                    string checkQuery =
                        "SELECT COUNT(*) FROM Users WHERE Email=@Email";

                    SqlCommand checkCmd =
                        new SqlCommand(checkQuery, con);

                    checkCmd.Parameters.AddWithValue("@Email", Email);

                    con.Open();

                    int count =
                        Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count > 0)
                    {
                        ViewBag.Error = "Email already exists";
                        return View();
                    }

                    con.Close();

                    SqlCommand cmd =
                        new SqlCommand("sp_RegisterUser", con);

                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FullName", FullName);
                    cmd.Parameters.AddWithValue("@Email", Email);
                    cmd.Parameters.AddWithValue("@Password", Password);
                    cmd.Parameters.AddWithValue("@MobileNo", MobileNo);
                    cmd.Parameters.AddWithValue("@Address", Address);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                TempData["Success"] =
                    "Registration Successful";

                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // ================= LOGIN =================

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(
            string Email,
            string Password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Email))
                {
                    ViewBag.Error = "Email is required";
                    return View();
                }

                if (string.IsNullOrWhiteSpace(Password))
                {
                    ViewBag.Error = "Password is required";
                    return View();
                }

                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    SqlCommand cmd =
                        new SqlCommand("sp_LoginUser", con);

                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Email", Email);
                    cmd.Parameters.AddWithValue("@Password", Password);

                    con.Open();

                    SqlDataReader dr =
                        cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        Session["UserId"] =
                            dr["UserId"].ToString();

                        Session["UserName"] =
                            dr["FullName"].ToString();

                        Session["Email"] =
                            dr["Email"].ToString();

                        return RedirectToAction(
                            "Dashboard",
                            "User");
                    }

                    ViewBag.Error =
                        "Invalid Email or Password";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View();
        }

        // ================= LOGOUT =================

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            return RedirectToAction("Login");
        }

        // ================= FORGOT PASSWORD =================

        public ActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ForgotPassword(string Email)
        {
            ViewBag.Message =
                "Reset Password link sent successfully";

            return View();
        }

        // ================= RESET PASSWORD =================

        public ActionResult ResetPassword()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ResetPassword(
            string Email,
            string NewPassword,
            string ConfirmPassword)
        {
            try
            {
                if (NewPassword != ConfirmPassword)
                {
                    ViewBag.Error =
                        "Passwords do not match";

                    return View();
                }

                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query =
                        @"UPDATE Users
                          SET Password=@Password
                          WHERE Email=@Email";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@Password",
                        NewPassword);

                    cmd.Parameters.AddWithValue(
                        "@Email",
                        Email);

                    con.Open();

                    int rows =
                        cmd.ExecuteNonQuery();

                    if (rows == 0)
                    {
                        ViewBag.Error =
                            "Email not found";

                        return View();
                    }
                }

                TempData["Success"] =
                    "Password reset successful";

                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View();
        }

        // ================= REMOTE VALIDATION =================

        public JsonResult CheckEmailExists(string Email)
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query =
                    "SELECT COUNT(*) FROM Users WHERE Email=@Email";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Email", Email);

                con.Open();

                int count =
                    Convert.ToInt32(cmd.ExecuteScalar());

                return Json(
                    count == 0,
                    JsonRequestBehavior.AllowGet);
            }
        }
    }
}