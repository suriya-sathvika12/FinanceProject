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
    public class ClaimController : Controller
    {
        SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["InsuranceDB"].ConnectionString);

        // ================= CREATE CLAIM =================

        public ActionResult CreateClaim()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CreateClaim(
            int PolicyId,
            string ClaimReason,
            decimal ClaimAmount)
        {
            try
            {
                if (PolicyId <= 0)
                {
                    ViewBag.Error = "Policy Number Required";
                    return View();
                }

                if (string.IsNullOrEmpty(ClaimReason))
                {
                    ViewBag.Error = "Claim Reason Required";
                    return View();
                }

                if (ClaimAmount <= 0)
                {
                    ViewBag.Error = "Claim Amount Must Be Greater Than Zero";
                    return View();
                }

                SqlCommand cmd =
                    new SqlCommand("sp_CreateClaim", con);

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
                con.Close();

                TempData["Success"] =
                    "Claim Submitted Successfully";

                return RedirectToAction("ClaimHistory");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View();
        }

        // ================= CLAIM HISTORY =================

        public ActionResult ClaimHistory(int PolicyId)
        {
            DataTable dt = new DataTable();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_GetClaimHistory",
                    con);

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@PolicyId",
                PolicyId);

            SqlDataAdapter da =
                new SqlDataAdapter(cmd);

            da.Fill(dt);

            return View(dt);
        }

        // ================= CLAIM DETAILS =================

        public ActionResult ClaimDetails(int id)
        {
            DataTable dt = new DataTable();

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

            return View(dt);
        }

        // ================= APPROVE CLAIM =================

        public ActionResult ApproveClaim(int id)
        {
            try
            {
                string query = @"
                    UPDATE Claims
                    SET Status='Approved'
                    WHERE ClaimId=@ClaimId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ClaimId",
                    id);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                return RedirectToAction("ClaimHistory");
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
                string query = @"
                    UPDATE Claims
                    SET Status='Rejected'
                    WHERE ClaimId=@ClaimId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ClaimId",
                    id);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                return RedirectToAction("ClaimHistory");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View();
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
    }
}