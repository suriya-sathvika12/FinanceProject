using System.Linq;
using System.Web.Mvc;
using InsuranceManagementSystem.Models;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace InsuranceManagementSystem.Controllers
{
    public class UserController : Controller
    {
        SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["InsuranceDB"].ConnectionString);

        // ================= DASHBOARD =================

        public ActionResult Dashboard()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.UserName = Session["UserName"];

            return View();
        }

        // ================= MY POLICIES =================

        public ActionResult MyPolicies()
        {
            DataTable dt = new DataTable();

            try
            {
                string query = @"
                    SELECT *
                    FROM vw_ActivePolicies";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                da.Fill(dt);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View(dt);
        }

        // ================= MY CLAIMS =================

        public ActionResult MyClaims()
        {
            DataTable dt = new DataTable();

            try
            {
                string query = @"
                    SELECT *
                    FROM Claims
                    ORDER BY ClaimDate DESC";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                da.Fill(dt);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View(dt);
        }

        // ================= MY RENEWALS =================

        public ActionResult MyRenewals()
        {
            DataTable dt = new DataTable();

            try
            {
                string query = @"
                    SELECT *
                    FROM Renewals
                    ORDER BY RenewalDate DESC";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                da.Fill(dt);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View(dt);
        }

        // ================= USER PROFILE =================

        public ActionResult UserProfile()
        {
            DataTable dt = new DataTable();

            try
            {
                int UserId =
                    Convert.ToInt32(Session["UserId"]);

                string query =
                    "SELECT * FROM Users WHERE UserId=@UserId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@UserId",
                    UserId);

                SqlDataAdapter da =
                    new SqlDataAdapter(cmd);

                da.Fill(dt);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View(dt);
        }

        // ================= EDIT PROFILE =================

        public ActionResult EditProfile()
        {
            DataTable dt = new DataTable();

            try
            {
                int UserId =
                    Convert.ToInt32(Session["UserId"]);

                string query =
                    "SELECT * FROM Users WHERE UserId=@UserId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@UserId",
                    UserId);

                SqlDataAdapter da =
                    new SqlDataAdapter(cmd);

                da.Fill(dt);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View(dt);
        }

        [HttpPost]
        public ActionResult EditProfile(
            string FullName,
            string MobileNo,
            string Address)
        {
            try
            {
                int UserId =
                    Convert.ToInt32(Session["UserId"]);

                string query = @"
                    UPDATE Users
                    SET FullName=@FullName,
                        MobileNo=@MobileNo,
                        Address=@Address
                    WHERE UserId=@UserId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@FullName",
                    FullName);

                cmd.Parameters.AddWithValue(
                    "@MobileNo",
                    MobileNo);

                cmd.Parameters.AddWithValue(
                    "@Address",
                    Address);

                cmd.Parameters.AddWithValue(
                    "@UserId",
                    UserId);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                TempData["Success"] =
                    "Profile Updated Successfully";

                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View();
        }

        // ================= CHANGE PASSWORD =================

        public ActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ChangePassword(
            string CurrentPassword,
            string NewPassword)
        {
            try
            {
                int UserId =
                    Convert.ToInt32(Session["UserId"]);

                string checkQuery =
                    "SELECT COUNT(*) FROM Users WHERE UserId=@UserId AND Password=@Password";

                SqlCommand checkCmd =
                    new SqlCommand(checkQuery, con);

                checkCmd.Parameters.AddWithValue(
                    "@UserId",
                    UserId);

                checkCmd.Parameters.AddWithValue(
                    "@Password",
                    CurrentPassword);

                con.Open();

                int count =
                    (int)checkCmd.ExecuteScalar();

                con.Close();

                if (count == 0)
                {
                    ViewBag.Error =
                        "Current Password Incorrect";

                    return View();
                }

                string updateQuery =
                    "UPDATE Users SET Password=@Password WHERE UserId=@UserId";

                SqlCommand updateCmd =
                    new SqlCommand(updateQuery, con);

                updateCmd.Parameters.AddWithValue(
                    "@Password",
                    NewPassword);

                updateCmd.Parameters.AddWithValue(
                    "@UserId",
                    UserId);

                con.Open();
                updateCmd.ExecuteNonQuery();
                con.Close();

                TempData["Success"] =
                    "Password Changed Successfully";

                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View();
        }
    }
}