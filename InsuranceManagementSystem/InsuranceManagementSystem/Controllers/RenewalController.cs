using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace InsuranceManagementSystem.Controllers
{
    public class RenewalController : Controller
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["InsuranceDB"].ConnectionString;

        // ================= RENEW POLICY =================

        public ActionResult RenewPolicy()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        public ActionResult RenewPolicy(
            int PolicyId,
            DateTime NewExpiryDate,
            decimal Amount)
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            try
            {
                if (!PolicyExists(PolicyId))
                {
                    ViewBag.Error =
                        "Policy Not Found";

                    return View();
                }

                if (!PolicyActive(PolicyId))
                {
                    ViewBag.Error =
                        "Policy Is Not Active";

                    return View();
                }

                if (NewExpiryDate <= DateTime.Now.Date)
                {
                    ViewBag.Error =
                        "Invalid Expiry Date";

                    return View();
                }

                if (Amount <= 0)
                {
                    ViewBag.Error =
                        "Invalid Renewal Amount";

                    return View();
                }

                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    SqlCommand cmd =
                        new SqlCommand(
                            "sp_RenewPolicy",
                            con);

                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@PolicyId",
                        PolicyId);

                    cmd.Parameters.AddWithValue(
                        "@NewExpiryDate",
                        NewExpiryDate);

                    cmd.Parameters.AddWithValue(
                        "@Amount",
                        Amount);

                    con.Open();

                    cmd.ExecuteNonQuery();

                    TempData["Success"] =
                        "Policy Renewed Successfully";
                }

                return RedirectToAction(
                    "RenewalHistory");
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    ex.Message;
            }

            return View();
        }

        // ================= RENEWAL HISTORY =================

        public ActionResult RenewalHistory()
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
                            R.RenewalId,
                            R.PolicyId,
                            R.RenewalDate,
                            R.NewExpiryDate,
                            R.Amount,
                            P.PolicyNumber
                        FROM Renewals R
                        INNER JOIN Policies P
                            ON R.PolicyId = P.PolicyId
                        WHERE P.UserId=@UserId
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

        // ================= HELPER METHODS =================

        private bool PolicyExists(
            int PolicyId)
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query =
                    @"SELECT COUNT(*)
                      FROM Policies
                      WHERE PolicyId=@PolicyId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@PolicyId",
                    PolicyId);

                con.Open();

                int count =
                    Convert.ToInt32(
                        cmd.ExecuteScalar());

                return count > 0;
            }
        }

        private bool PolicyActive(
            int PolicyId)
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query =
                    @"SELECT COUNT(*)
                      FROM Policies
                      WHERE PolicyId=@PolicyId
                      AND PolicyStatus='Active'";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@PolicyId",
                    PolicyId);

                con.Open();

                int count =
                    Convert.ToInt32(
                        cmd.ExecuteScalar());

                return count > 0;
            }
        }
    }
}