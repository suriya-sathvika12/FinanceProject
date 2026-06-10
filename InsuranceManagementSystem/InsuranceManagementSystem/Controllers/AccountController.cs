using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;


namespace InsuranceManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["InsuranceDB"].ConnectionString);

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
            string MobileNo,
            string Address)
        {
            try
            {
                if (string.IsNullOrEmpty(FullName))
                {
                    ViewBag.Error = "Full Name Required";
                    return View();
                }

                if (string.IsNullOrEmpty(Email))
                {
                    ViewBag.Error = "Email Required";
                    return View();
                }

                if (string.IsNullOrEmpty(Password))
                {
                    ViewBag.Error = "Password Required";
                    return View();
                }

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
                con.Close();

                TempData["Success"] =
                    "Registration Successful";

                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View();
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

                    con.Close();

                    return RedirectToAction(
                        "Dashboard",
                        "User");
                }

                con.Close();

                ViewBag.Error =
                    "Invalid Email or Password";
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
                "Reset Password Link Sent";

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
            string NewPassword)
        {
            try
            {
                string query =
                    "UPDATE Users SET Password=@Password WHERE Email=@Email";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@Password",
                    NewPassword);

                cmd.Parameters.AddWithValue(
                    "@Email",
                    Email);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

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
            string query =
                "SELECT COUNT(*) FROM Users WHERE Email=@Email";

            SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Email", Email);

            con.Open();

            int count =
                (int)cmd.ExecuteScalar();

            con.Close();

            return Json(count == 0,
                JsonRequestBehavior.AllowGet);
        }
    }
}