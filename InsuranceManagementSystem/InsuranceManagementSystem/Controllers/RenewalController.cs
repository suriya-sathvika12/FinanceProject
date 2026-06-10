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
    public class RenewalController : Controller
    {
        SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["InsuranceDB"].ConnectionString);

        // ================= RENEW POLICY =================

        public ActionResult RenewPolicy()
        {
            return View();
        }

        [HttpPost]
        public ActionResult RenewPolicy(
            int PolicyId,
            DateTime NewExpiryDate,
            decimal Amount)
        {
            try
            {
                // Policy Exists Validation

                if (!PolicyExists(PolicyId))
                {
                    ViewBag.Error =
                        "Policy Not Found";

                    return View();
                }

                // Policy Active Validation

                if (!PolicyActive(PolicyId))
                {
                    ViewBag.Error =
                        "Policy Is Not Active";

                    return View();
                }

                // Expiry Date Validation

                if (NewExpiryDate <= DateTime.Now.Date)
                {
                    ViewBag.Error =
                        "Invalid Expiry Date";

                    return View();
                }

                SqlCommand cmd =
                    new SqlCommand("sp_RenewPolicy", con);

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
                con.Close();

                TempData["Success"] =
                    "Policy Renewed Successfully";

                return RedirectToAction(
                    "RenewalHistory");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View();
        }

        // ================= RENEWAL HISTORY =================

        public ActionResult RenewalHistory()
        {
            DataTable dt = new DataTable();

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
                ORDER BY R.RenewalDate DESC";

            SqlDataAdapter da =
                new SqlDataAdapter(query, con);

            da.Fill(dt);

            return View(dt);
        }

        // ================= REMOTE VALIDATION =================

        public JsonResult CheckPolicyNumber(
            string PolicyNumber)
        {
            string query =
                "SELECT COUNT(*) FROM Policies WHERE PolicyNumber=@PolicyNumber";

            SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@PolicyNumber",
                PolicyNumber);

            con.Open();

            int count =
                (int)cmd.ExecuteScalar();

            con.Close();

            return Json(count > 0,
                JsonRequestBehavior.AllowGet);
        }

        // ================= HELPER METHODS =================

        private bool PolicyExists(int PolicyId)
        {
            string query =
                "SELECT COUNT(*) FROM Policies WHERE PolicyId=@PolicyId";

            SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@PolicyId",
                PolicyId);

            con.Open();

            int count =
                (int)cmd.ExecuteScalar();

            con.Close();

            return count > 0;
        }

        private bool PolicyActive(int PolicyId)
        {
            string query =
                "SELECT COUNT(*) FROM Policies WHERE PolicyId=@PolicyId AND PolicyStatus='Active'";

            SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@PolicyId",
                PolicyId);

            con.Open();

            int count =
                (int)cmd.ExecuteScalar();

            con.Close();

            return count > 0;
        }
    }
}