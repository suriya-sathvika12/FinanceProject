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
    public class InsuranceController : Controller
    {
        SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["InsuranceDB"].ConnectionString);

        // GET
        public ActionResult BuyInsurance()
        {
            LoadPlans();
            return View();
        }

        // POST
        [HttpPost]
        public ActionResult BuyInsurance(
            int UserId,
            int VehicleId,
            int PlanId,
            string PolicyType,
            DateTime StartDate,
            DateTime EndDate,
            decimal PremiumAmount)
        {
            try
            {
                if (UserId <= 0)
                {
                    ViewBag.Error = "Invalid User";
                    LoadPlans();
                    return View();
                }

                if (VehicleId <= 0)
                {
                    ViewBag.Error = "Invalid Vehicle";
                    LoadPlans();
                    return View();
                }

                if (PlanId <= 0)
                {
                    ViewBag.Error = "Please Select Plan";
                    LoadPlans();
                    return View();
                }

                if (PremiumAmount <= 0)
                {
                    ViewBag.Error = "Invalid Premium";
                    LoadPlans();
                    return View();
                }

                string policyNumber =
                    GeneratePolicyNumber();

                SqlCommand cmd =
                    new SqlCommand("sp_BuyInsurance", con);

                cmd.CommandType =
                    CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@PolicyNumber",
                    policyNumber);

                cmd.Parameters.AddWithValue(
                    "@UserId",
                    UserId);

                cmd.Parameters.AddWithValue(
                    "@VehicleId",
                    VehicleId);

                cmd.Parameters.AddWithValue(
                    "@PlanId",
                    PlanId);

                cmd.Parameters.AddWithValue(
                    "@PolicyType",
                    PolicyType);

                cmd.Parameters.AddWithValue(
                    "@StartDate",
                    StartDate);

                cmd.Parameters.AddWithValue(
                    "@EndDate",
                    EndDate);

                cmd.Parameters.AddWithValue(
                    "@PremiumAmount",
                    PremiumAmount);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                TempData["PolicyNumber"] =
                    policyNumber;

                return RedirectToAction(
                    "PolicySuccess");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            LoadPlans();
            return View();
        }

        // PLAN LIST
        public void LoadPlans()
        {
            DataTable dt = new DataTable();

            SqlDataAdapter da =
                new SqlDataAdapter(
                    "SELECT * FROM InsurancePlans",
                    con);

            da.Fill(dt);

            ViewBag.PlanList = dt;
        }

        // GENERATE POLICY NUMBER
        public string GeneratePolicyNumber()
        {
            return "POL" +
                   DateTime.Now
                   .ToString("yyyyMMddHHmmss");
        }

        // VIEW POLICY DETAILS
        public ActionResult PolicyDetails(int id)
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT
                P.PolicyId,
                P.PolicyNumber,
                P.PolicyType,
                P.StartDate,
                P.EndDate,
                P.PremiumAmount,
                P.PolicyStatus,
                U.FullName,
                V.VehicleModel,
                I.PlanName
                FROM Policies P
                INNER JOIN Users U
                    ON P.UserId = U.UserId
                INNER JOIN Vehicles V
                    ON P.VehicleId = V.VehicleId
                INNER JOIN InsurancePlans I
                    ON P.PlanId = I.PlanId
                WHERE P.PolicyId=@PolicyId";

            SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@PolicyId",
                id);

            SqlDataAdapter da =
                new SqlDataAdapter(cmd);

            da.Fill(dt);

            return View(dt);
        }

        // SUCCESS PAGE
        public ActionResult PolicySuccess()
        {
            ViewBag.PolicyNumber =
                TempData["PolicyNumber"];

            return View();
        }

        // PLAN SELECTION
        public ActionResult SelectPlan()
        {
            LoadPlans();
            return View();
        }
    }
}