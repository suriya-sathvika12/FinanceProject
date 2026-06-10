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
    public class PaymentController : Controller
    {
        SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["InsuranceDB"].ConnectionString);

        // ================= MAKE PAYMENT =================

        public ActionResult MakePayment()
        {
            return View();
        }

        [HttpPost]
        public ActionResult MakePayment(
            int PolicyId,
            decimal Amount,
            string PaymentMode)
        {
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

                string transactionId =
                    "TXN" + DateTime.Now.ToString("yyyyMMddHHmmss");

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

                cmd.Parameters.AddWithValue("@PolicyId", PolicyId);
                cmd.Parameters.AddWithValue("@Amount", Amount);
                cmd.Parameters.AddWithValue("@PaymentMode", PaymentMode);
                cmd.Parameters.AddWithValue("@TransactionId", transactionId);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                TempData["TransactionId"] =
                    transactionId;

                return RedirectToAction("PaymentSuccess");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View();
        }

        // ================= PROCESS PAYMENT =================

        public ActionResult ProcessPayment(
            int PolicyId,
            decimal Amount,
            string PaymentMode)
        {
            try
            {
                string transactionId =
                    "TXN" + DateTime.Now.ToString("yyyyMMddHHmmss");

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

                cmd.Parameters.AddWithValue("@PolicyId", PolicyId);
                cmd.Parameters.AddWithValue("@Amount", Amount);
                cmd.Parameters.AddWithValue("@PaymentMode", PaymentMode);
                cmd.Parameters.AddWithValue("@TransactionId", transactionId);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                TempData["TransactionId"] =
                    transactionId;

                return RedirectToAction("PaymentSuccess");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View("MakePayment");
        }

        // ================= PAYMENT SUCCESS =================

        public ActionResult PaymentSuccess()
        {
            ViewBag.TransactionId =
                TempData["TransactionId"];

            ViewBag.Message =
                "Payment Completed Successfully";

            return View();
        }

        // ================= PAYMENT HISTORY =================

        public ActionResult PaymentHistory()
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT
                PaymentId,
                PolicyId,
                Amount,
                PaymentDate,
                PaymentMode,
                TransactionId,
                PaymentStatus
                FROM Payments
                ORDER BY PaymentDate DESC";

            SqlDataAdapter da =
                new SqlDataAdapter(query, con);

            da.Fill(dt);

            return View(dt);
        }
    }
}