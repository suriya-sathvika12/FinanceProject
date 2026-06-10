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
    public class AdminController : Controller
    {
        SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["InsuranceDB"].ConnectionString);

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
                string query =
                    "SELECT * FROM Admin WHERE Email=@Email AND Password=@Password";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.Parameters.AddWithValue("@Password", Password);

                con.Open();

                SqlDataReader dr =
                    cmd.ExecuteReader();

                if (dr.Read())
                {
                    Session["AdminId"] =
                        dr["AdminId"].ToString();

                    Session["AdminName"] =
                        dr["AdminName"].ToString();

                    con.Close();

                    return RedirectToAction("Dashboard");
                }

                con.Close();

                ViewBag.Error =
                    "Invalid Login";
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View();
        }

        // ================= DASHBOARD =================

        public ActionResult Dashboard()
        {
            return View();
        }

        // ================= MANAGE USERS =================

        public ActionResult ManageUsers()
        {
            DataTable dt = new DataTable();

            SqlDataAdapter da =
                new SqlDataAdapter(
                    "SELECT * FROM Users",
                    con);

            da.Fill(dt);

            return View(dt);
        }

        // ================= MANAGE POLICIES =================

        public ActionResult ManagePolicies()
        {
            DataTable dt = new DataTable();

            SqlDataAdapter da =
                new SqlDataAdapter(
                    "SELECT * FROM Policies",
                    con);

            da.Fill(dt);

            return View(dt);
        }

        // ================= MANAGE CLAIMS =================

        public ActionResult ManageClaims()
        {
            DataTable dt = new DataTable();

            SqlDataAdapter da =
                new SqlDataAdapter(
                    "SELECT * FROM Claims",
                    con);

            da.Fill(dt);

            return View(dt);
        }

        // ================= APPROVE CLAIM =================

        public ActionResult ApproveClaim(int id)
        {
            try
            {
                string query =
                    "UPDATE Claims SET Status='Approved' WHERE ClaimId=@ClaimId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ClaimId",
                    id);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                return RedirectToAction("ManageClaims");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View();
        }

        // ================= REJECT CLAIM =================

        public ActionResult RejectClaim(int id)
        {
            try
            {
                string query =
                    "UPDATE Claims SET Status='Rejected' WHERE ClaimId=@ClaimId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ClaimId",
                    id);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                return RedirectToAction("ManageClaims");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View();
        }

        // ================= SET CLAIM AMOUNT =================

        public ActionResult SetClaimAmount(int id)
        {
            ViewBag.ClaimId = id;
            return View();
        }

        [HttpPost]
        public ActionResult SetClaimAmount(
            int ClaimId,
            decimal ClaimAmount)
        {
            try
            {
                string query =
                    "UPDATE Claims SET ClaimAmount=@ClaimAmount WHERE ClaimId=@ClaimId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ClaimAmount",
                    ClaimAmount);

                cmd.Parameters.AddWithValue(
                    "@ClaimId",
                    ClaimId);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                return RedirectToAction("ManageClaims");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View();
        }

        // ================= REPORTS =================

        public ActionResult Reports()
        {
            DataSet ds = new DataSet();

            try
            {
                SqlDataAdapter users =
                    new SqlDataAdapter(
                        "SELECT * FROM Users",
                        con);

                SqlDataAdapter policies =
                    new SqlDataAdapter(
                        "SELECT * FROM Policies",
                        con);

                SqlDataAdapter claims =
                    new SqlDataAdapter(
                        "SELECT * FROM Claims",
                        con);

                SqlDataAdapter payments =
                    new SqlDataAdapter(
                        "SELECT * FROM Payments",
                        con);

                users.Fill(ds, "Users");
                policies.Fill(ds, "Policies");
                claims.Fill(ds, "Claims");
                payments.Fill(ds, "Payments");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View(ds);
        }

        // ================= LOGOUT =================

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            return RedirectToAction("Login");
        }
    }
}