using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace InsuranceManagementSystem.Controllers
{
    public class ClaimController : Controller
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["InsuranceDB"].ConnectionString;

        // ================= CREATE CLAIM =================

        public ActionResult CreateClaim()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        public ActionResult CreateClaim(
            int PolicyId,
            string ClaimReason,
            decimal ClaimAmount)
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            try
            {
                if (PolicyId <= 0)
                {
                    ViewBag.Error = "Policy Number Required";
                    return View();
                }

                if (string.IsNullOrWhiteSpace(ClaimReason))
                {
                    ViewBag.Error = "Claim Reason Required";
                    return View();
                }

                if (ClaimAmount <= 0)
                {
                    ViewBag.Error =
                        "Claim Amount Must Be Greater Than Zero";
                    return View();
                }

                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    // Check Policy Exists

                    string checkQuery =
                        "SELECT COUNT(*) FROM Policies WHERE PolicyId=@PolicyId";

                    SqlCommand checkCmd =
                        new SqlCommand(checkQuery, con);

                    checkCmd.Parameters.AddWithValue(
                        "@PolicyId",
                        PolicyId);

                    con.Open();

                    int count =
                        Convert.ToInt32(
                            checkCmd.ExecuteScalar());

                    con.Close();

                    if (count == 0)
                    {
                        ViewBag.Error =
                            "Invalid Policy";

                        return View();
                    }

                    // Create Claim

                    SqlCommand cmd =
                        new SqlCommand(
                            "sp_CreateClaim",
                            con);

                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@PolicyId",
                        PolicyId);

                    cmd.Parameters.AddWithValue(
                        "@ClaimReason",
                        ClaimReason);

                    cmd.Parameters.AddWithValue(
                        "@ClaimAmount",
                        ClaimAmount);

                    con.Open();

                    cmd.ExecuteNonQuery();
                }

                TempData["Success"] =
                    "Claim Submitted Successfully";

                return RedirectToAction(
                    "ClaimHistory");
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    ex.Message;
            }

            return View();
        }

        // ================= CLAIM HISTORY =================

        public ActionResult ClaimHistory()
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
                            C.ClaimId,
                            P.PolicyNumber,
                            C.ClaimReason,
                            C.ClaimAmount,
                            C.Status,
                            C.ClaimDate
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

        // ================= CLAIM DETAILS =================

        public ActionResult ClaimDetails(int id)
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            DataTable dt =
                new DataTable();

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT *
                        FROM vw_ClaimDetails
                        WHERE ClaimId=@ClaimId";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@ClaimId",
                        id);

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

        // ================= REMOTE VALIDATION =================

        public JsonResult CheckPolicyNumber(
            string PolicyNumber)
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query =
                        @"SELECT COUNT(*)
                          FROM Policies
                          WHERE PolicyNumber=@PolicyNumber";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@PolicyNumber",
                        PolicyNumber);

                    con.Open();

                    int count =
                        Convert.ToInt32(
                            cmd.ExecuteScalar());

                    return Json(
                        count > 0,
                        JsonRequestBehavior.AllowGet);
                }
            }
            catch
            {
                return Json(
                    false,
                    JsonRequestBehavior.AllowGet);
            }
        }
    }
}