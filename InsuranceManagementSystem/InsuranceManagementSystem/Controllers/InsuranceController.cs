using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace InsuranceManagementSystem.Controllers
{
    public class InsuranceController : Controller
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["InsuranceDB"].ConnectionString;

        // ================= BUY INSURANCE =================

        public ActionResult BuyInsurance()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            LoadPlans();

            return View();
        }

        [HttpPost]
        public ActionResult BuyInsurance(
            int VehicleId,
            int PlanId,
            string PolicyType,
            DateTime StartDate,
            DateTime EndDate,
            decimal PremiumAmount)
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            try
            {
                int userId =
                    Convert.ToInt32(Session["UserId"]);

                if (VehicleId <= 0)
                {
                    ViewBag.Error = "Please Select Vehicle";
                    LoadPlans();
                    return View();
                }

                if (PlanId <= 0)
                {
                    ViewBag.Error = "Please Select Plan";
                    LoadPlans();
                    return View();
                }

                if (string.IsNullOrWhiteSpace(PolicyType))
                {
                    ViewBag.Error = "Policy Type Required";
                    LoadPlans();
                    return View();
                }

                if (PremiumAmount <= 0)
                {
                    ViewBag.Error = "Invalid Premium Amount";
                    LoadPlans();
                    return View();
                }

                if (EndDate <= StartDate)
                {
                    ViewBag.Error =
                        "End Date must be greater than Start Date";

                    LoadPlans();
                    return View();
                }

                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    // Check Vehicle Exists

                    string vehicleQuery =
                        @"SELECT COUNT(*)
                          FROM Vehicles
                          WHERE VehicleId=@VehicleId";

                    SqlCommand vehicleCmd =
                        new SqlCommand(vehicleQuery, con);

                    vehicleCmd.Parameters.AddWithValue(
                        "@VehicleId",
                        VehicleId);

                    con.Open();

                    int vehicleCount =
                        Convert.ToInt32(
                            vehicleCmd.ExecuteScalar());

                    con.Close();

                    if (vehicleCount == 0)
                    {
                        ViewBag.Error = "Invalid Vehicle";

                        LoadPlans();

                        return View();
                    }

                    string policyNumber =
                        GeneratePolicyNumber();

                    SqlCommand cmd =
                        new SqlCommand(
                            "sp_BuyInsurance",
                            con);

                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@PolicyNumber",
                        policyNumber);

                    cmd.Parameters.AddWithValue(
                        "@UserId",
                        userId);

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

                    TempData["PolicyNumber"] =
                        policyNumber;

                    TempData["Success"] =
                        "Insurance Purchased Successfully";
                }

                return RedirectToAction(
                    "PolicySuccess");
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    ex.Message;
            }

            LoadPlans();

            return View();
        }

        // ================= LOAD PLANS =================

        public void LoadPlans()
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                SqlDataAdapter da =
                    new SqlDataAdapter(
                        "SELECT * FROM InsurancePlans",
                        con);

                da.Fill(dt);
            }

            ViewBag.PlanList = dt;
        }

        // ================= GENERATE POLICY NUMBER =================

        public string GeneratePolicyNumber()
        {
            return "POL" +
                   DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        // ================= POLICY DETAILS =================

        public ActionResult PolicyDetails(int id)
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
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    ex.Message;
            }

            return View(dt);
        }

        // ================= POLICY SUCCESS =================

        public ActionResult PolicySuccess()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            ViewBag.PolicyNumber =
                TempData["PolicyNumber"];

            return View();
        }

        // ================= SELECT PLAN =================

        public ActionResult SelectPlan()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            LoadPlans();

            return View();
        }
    }
}