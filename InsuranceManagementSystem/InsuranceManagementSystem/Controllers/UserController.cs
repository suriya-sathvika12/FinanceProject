using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace InsuranceManagementSystem.Controllers
{
    public class UserController : Controller
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["InsuranceDB"].ConnectionString;

        // ================= DASHBOARD =================

        public ActionResult Dashboard()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            ViewBag.UserName =
                Session["UserName"];

            return View();
        }

        // ================= MY POLICIES =================

        public ActionResult MyPolicies()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            DataTable dt =
                new DataTable();

            try
            {
                int userId =
                    Convert.ToInt32(
                        Session["UserId"]);

                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT
                            P.PolicyId,
                            P.PolicyNumber,
                            P.PolicyType,
                            P.StartDate,
                            P.EndDate,
                            P.PremiumAmount,
                            P.PolicyStatus,
                            V.VehicleModel,
                            I.PlanName
                        FROM Policies P
                        INNER JOIN Vehicles V
                            ON P.VehicleId = V.VehicleId
                        INNER JOIN InsurancePlans I
                            ON P.PlanId = I.PlanId
                        WHERE P.UserId = @UserId";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@UserId",
                        userId);

                    SqlDataAdapter da =
                        new SqlDataAdapter(cmd);

                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    ex.Message;
            }

            return View(dt);
        }

        // ================= MY CLAIMS =================

        public ActionResult MyClaims()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            DataTable dt =
                new DataTable();

            try
            {
                int userId =
                    Convert.ToInt32(
                        Session["UserId"]);

                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT
                            C.*
                        FROM Claims C
                        INNER JOIN Policies P
                            ON C.PolicyId = P.PolicyId
                        WHERE P.UserId = @UserId
                        ORDER BY C.ClaimDate DESC";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@UserId",
                        userId);

                    SqlDataAdapter da =
                        new SqlDataAdapter(cmd);

                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    ex.Message;
            }

            return View(dt);
        }

        // ================= MY RENEWALS =================

        public ActionResult MyRenewals()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            DataTable dt =
                new DataTable();

            try
            {
                int userId =
                    Convert.ToInt32(
                        Session["UserId"]);

                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT
                            R.*,
                            P.PolicyNumber
                        FROM Renewals R
                        INNER JOIN Policies P
                            ON R.PolicyId = P.PolicyId
                        WHERE P.UserId = @UserId
                        ORDER BY R.RenewalDate DESC";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@UserId",
                        userId);

                    SqlDataAdapter da =
                        new SqlDataAdapter(cmd);

                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    ex.Message;
            }

            return View(dt);
        }

        // ================= USER PROFILE =================

        public ActionResult UserProfile()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            DataTable dt =
                new DataTable();

            try
            {
                int userId =
                    Convert.ToInt32(
                        Session["UserId"]);

                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query =
                        @"SELECT *
                          FROM Users
                          WHERE UserId=@UserId";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@UserId",
                        userId);

                    SqlDataAdapter da =
                        new SqlDataAdapter(cmd);

                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    ex.Message;
            }

            return View(dt);
        }

        // ================= EDIT PROFILE =================

        public ActionResult EditProfile()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            DataTable dt =
                new DataTable();

            try
            {
                int userId =
                    Convert.ToInt32(
                        Session["UserId"]);

                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query =
                        @"SELECT *
                          FROM Users
                          WHERE UserId=@UserId";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@UserId",
                        userId);

                    SqlDataAdapter da =
                        new SqlDataAdapter(cmd);

                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    ex.Message;
            }

            return View(dt);
        }

        [HttpPost]
        public ActionResult EditProfile(
            string FullName,
            string MobileNo,
            string Address)
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            try
            {
                int userId =
                    Convert.ToInt32(
                        Session["UserId"]);

                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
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
                        userId);

                    con.Open();

                    cmd.ExecuteNonQuery();
                }

                TempData["Success"] =
                    "Profile Updated Successfully";

                return RedirectToAction(
                    "UserProfile");
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    ex.Message;
            }

            return View();
        }

        // ================= CHANGE PASSWORD =================

        public ActionResult ChangePassword()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        public ActionResult ChangePassword(
            string CurrentPassword,
            string NewPassword,
            string ConfirmPassword)
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            try
            {
                if (NewPassword != ConfirmPassword)
                {
                    ViewBag.Error =
                        "Passwords Do Not Match";

                    return View();
                }

                int userId =
                    Convert.ToInt32(
                        Session["UserId"]);

                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string checkQuery =
                        @"SELECT COUNT(*)
                          FROM Users
                          WHERE UserId=@UserId
                          AND Password=@Password";

                    SqlCommand checkCmd =
                        new SqlCommand(checkQuery, con);

                    checkCmd.Parameters.AddWithValue(
                        "@UserId",
                        userId);

                    checkCmd.Parameters.AddWithValue(
                        "@Password",
                        CurrentPassword);

                    con.Open();

                    int count =
                        Convert.ToInt32(
                            checkCmd.ExecuteScalar());

                    con.Close();

                    if (count == 0)
                    {
                        ViewBag.Error =
                            "Current Password Incorrect";

                        return View();
                    }

                    string updateQuery =
                        @"UPDATE Users
                          SET Password=@Password
                          WHERE UserId=@UserId";

                    SqlCommand updateCmd =
                        new SqlCommand(updateQuery, con);

                    updateCmd.Parameters.AddWithValue(
                        "@Password",
                        NewPassword);

                    updateCmd.Parameters.AddWithValue(
                        "@UserId",
                        userId);

                    con.Open();

                    updateCmd.ExecuteNonQuery();
                }

                TempData["Success"] =
                    "Password Changed Successfully";

                return RedirectToAction(
                    "UserProfile");
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    ex.Message;
            }

            return View();
        }
    }
}