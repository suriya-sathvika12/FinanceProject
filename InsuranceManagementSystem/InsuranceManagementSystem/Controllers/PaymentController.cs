using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace InsuranceManagementSystem.Controllers
{
    public class PaymentController : Controller
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["InsuranceDB"].ConnectionString;

        // ================= MAKE PAYMENT =================

        public ActionResult MakePayment()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        public ActionResult MakePayment(
            int PolicyId,
            decimal Amount,
            string PaymentMode)
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            try
            {
                if (PolicyId <= 0)
                {
                    ViewBag.Error = "Invalid Policy";
                    return View();
                }

                if (Amount <= 0)
                {
                    ViewBag.Error = "Invalid Amount";
                    return View();
                }

                if (string.IsNullOrWhiteSpace(PaymentMode))
                {
                    ViewBag.Error = "Select Payment Mode";
                    return View();
                }

                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    // Check Policy Exists

                    string policyQuery =
                        @"SELECT COUNT(*)
                          FROM Policies
                          WHERE PolicyId=@PolicyId";

                    SqlCommand policyCmd =
                        new SqlCommand(policyQuery, con);

                    policyCmd.Parameters.AddWithValue(
                        "@PolicyId",
                        PolicyId);

                    con.Open();

                    int policyCount =
                        Convert.ToInt32(
                            policyCmd.ExecuteScalar());

                    con.Close();

                    if (policyCount == 0)
                    {
                        ViewBag.Error =
                            "Policy Not Found";

                        return View();
                    }

                    string transactionId =
                        "TXN" +
                        DateTime.Now.ToString(
                            "yyyyMMddHHmmss");

                    string query = @"
                        INSERT INTO Payments
                        (
                            PolicyId,
                            Amount,
                            PaymentMode,
                            TransactionId,
                            PaymentStatus
                        )
                        VALUES
                        (
                            @PolicyId,
                            @Amount,
                            @PaymentMode,
                            @TransactionId,
                            'Success'
                        )";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@PolicyId",
                        PolicyId);

                    cmd.Parameters.AddWithValue(
                        "@Amount",
                        Amount);

                    cmd.Parameters.AddWithValue(
                        "@PaymentMode",
                        PaymentMode);

                    cmd.Parameters.AddWithValue(
                        "@TransactionId",
                        transactionId);

                    con.Open();

                    cmd.ExecuteNonQuery();

                    TempData["TransactionId"] =
                        transactionId;

                    TempData["Success"] =
                        "Payment Completed Successfully";
                }

                return RedirectToAction(
                    "PaymentSuccess");
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    ex.Message;
            }

            return View();
        }

        // ================= PAYMENT SUCCESS =================

        public ActionResult PaymentSuccess()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            ViewBag.TransactionId =
                TempData["TransactionId"];

            ViewBag.Message =
                "Payment Completed Successfully";

            return View();
        }

        // ================= PAYMENT HISTORY =================

        public ActionResult PaymentHistory()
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
                            PM.PaymentId,
                            PM.PolicyId,
                            PM.Amount,
                            PM.PaymentDate,
                            PM.PaymentMode,
                            PM.TransactionId,
                            PM.PaymentStatus
                        FROM Payments PM
                        INNER JOIN Policies P
                            ON PM.PolicyId = P.PolicyId
                        WHERE P.UserId=@UserId
                        ORDER BY PM.PaymentDate DESC";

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
    }
}