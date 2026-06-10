using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace InsuranceManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["InsuranceDB"].ConnectionString;

        // ================= LOGIN =================

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string Email, string Password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Email))
                {
                    ViewBag.Error = "Email Required";
                    return View();
                }

                if (string.IsNullOrWhiteSpace(Password))
                {
                    ViewBag.Error = "Password Required";
                    return View();
                }

                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    SqlCommand cmd =
                        new SqlCommand(
                            "SELECT * FROM Admin WHERE Email=@Email AND Password=@Password",
                            con);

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

                        return RedirectToAction("Dashboard");
                    }

                    ViewBag.Error = "Invalid Login";
                }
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
            if (Session["AdminId"] == null)
                return RedirectToAction("Login");

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    ViewBag.TotalUsers =
                        Convert.ToInt32(
                            new SqlCommand(
                                "SELECT COUNT(*) FROM Users",
                                con).ExecuteScalar());

                    ViewBag.TotalPolicies =
                        Convert.ToInt32(
                            new SqlCommand(
                                "SELECT COUNT(*) FROM Policies",
                                con).ExecuteScalar());

                    ViewBag.TotalClaims =
                        Convert.ToInt32(
                            new SqlCommand(
                                "SELECT COUNT(*) FROM Claims",
                                con).ExecuteScalar());

                    ViewBag.TotalPayments =
                        Convert.ToInt32(
                            new SqlCommand(
                                "SELECT COUNT(*) FROM Payments",
                                con).ExecuteScalar());
                }
            }
            catch
            {
            }

            return View();
        }

        // ================= MANAGE USERS =================

        public ActionResult ManageUsers()
        {
            if (Session["AdminId"] == null)
                return RedirectToAction("Login");

            DataTable dt = new DataTable();

            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                SqlDataAdapter da =
                    new SqlDataAdapter(
                        "SELECT * FROM Users",
                        con);

                da.Fill(dt);
            }

            return View(dt);
        }

        // ================= MANAGE POLICIES =================

        public ActionResult ManagePolicies()
        {
            if (Session["AdminId"] == null)
                return RedirectToAction("Login");

            DataTable dt = new DataTable();

            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                SqlDataAdapter da =
                    new SqlDataAdapter(
                        "SELECT * FROM Policies",
                        con);

                da.Fill(dt);
            }

            return View(dt);
        }

        // ================= MANAGE CLAIMS =================

        public ActionResult ManageClaims()
        {
            if (Session["AdminId"] == null)
                return RedirectToAction("Login");

            DataTable dt = new DataTable();

            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                SqlDataAdapter da =
                    new SqlDataAdapter(
                        "SELECT * FROM vw_ClaimDetails",
                        con);

                da.Fill(dt);
            }

            return View(dt);
        }

        // ================= APPROVE CLAIM =================

        public ActionResult ApproveClaim(int id)
        {
            if (Session["AdminId"] == null)
                return RedirectToAction("Login");

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query =
                        "UPDATE Claims SET Status='Approved' WHERE ClaimId=@ClaimId";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@ClaimId", id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("ManageClaims");
        }

        // ================= REJECT CLAIM =================

        public ActionResult RejectClaim(int id)
        {
            if (Session["AdminId"] == null)
                return RedirectToAction("Login");

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query =
                        "UPDATE Claims SET Status='Rejected' WHERE ClaimId=@ClaimId";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@ClaimId", id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("ManageClaims");
        }

        // ================= SET CLAIM AMOUNT =================

        public ActionResult SetClaimAmount(int id)
        {
            if (Session["AdminId"] == null)
                return RedirectToAction("Login");

            ViewBag.ClaimId = id;

            return View();
        }

        [HttpPost]
        public ActionResult SetClaimAmount(
            int ClaimId,
            decimal ClaimAmount)
        {
            if (Session["AdminId"] == null)
                return RedirectToAction("Login");

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query =
                        @"UPDATE Claims
                          SET ClaimAmount=@ClaimAmount
                          WHERE ClaimId=@ClaimId";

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
                }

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
            if (Session["AdminId"] == null)
                return RedirectToAction("Login");

            DataSet ds = new DataSet();

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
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