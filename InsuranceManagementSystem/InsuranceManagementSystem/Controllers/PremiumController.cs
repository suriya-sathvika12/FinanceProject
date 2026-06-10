using System;
using System.Web.Mvc;

namespace InsuranceManagementSystem.Controllers
{
    public class PremiumController : Controller
    {
        // ================= ESTIMATE PREMIUM =================

        public ActionResult EstimatePremium()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        // ================= BIKE PREMIUM =================

        [HttpPost]
        public ActionResult CalculateBikePremium(
            string BikeModel,
            int ManufactureYear)
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            try
            {
                if (string.IsNullOrWhiteSpace(BikeModel))
                {
                    ViewBag.Error = "Bike Model Required";
                    return View("EstimatePremium");
                }

                if (ManufactureYear <= 0 ||
                    ManufactureYear > DateTime.Now.Year)
                {
                    ViewBag.Error = "Invalid Manufacture Year";
                    return View("EstimatePremium");
                }

                int age =
                    GetVehicleAge(ManufactureYear);

                decimal basePremium = 2000;

                decimal premium =
                    GenerateEstimate(
                        basePremium,
                        age);

                ViewBag.VehicleType =
                    "Bike";

                ViewBag.VehicleModel =
                    BikeModel;

                ViewBag.VehicleAge =
                    age;

                ViewBag.BasePremium =
                    basePremium;

                ViewBag.Premium =
                    premium;

                return View("EstimatePremium");
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    ex.Message;

                return View("EstimatePremium");
            }
        }

        // ================= CAR PREMIUM =================

        [HttpPost]
        public ActionResult CalculateCarPremium(
            string CarModel,
            int ManufactureYear)
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            try
            {
                if (string.IsNullOrWhiteSpace(CarModel))
                {
                    ViewBag.Error = "Car Model Required";
                    return View("EstimatePremium");
                }

                if (ManufactureYear <= 0 ||
                    ManufactureYear > DateTime.Now.Year)
                {
                    ViewBag.Error = "Invalid Manufacture Year";
                    return View("EstimatePremium");
                }

                int age =
                    GetVehicleAge(ManufactureYear);

                decimal basePremium = 5000;

                decimal premium =
                    GenerateEstimate(
                        basePremium,
                        age);

                ViewBag.VehicleType =
                    "Car";

                ViewBag.VehicleModel =
                    CarModel;

                ViewBag.VehicleAge =
                    age;

                ViewBag.BasePremium =
                    basePremium;

                ViewBag.Premium =
                    premium;

                return View("EstimatePremium");
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    ex.Message;

                return View("EstimatePremium");
            }
        }

        // ================= TRAVEL PREMIUM =================

        [HttpPost]
        public ActionResult CalculateTravelPremium(
            string Destination,
            int Days)
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            try
            {
                if (string.IsNullOrWhiteSpace(Destination))
                {
                    ViewBag.Error = "Destination Required";
                    return View("EstimatePremium");
                }

                if (Days <= 0)
                {
                    ViewBag.Error =
                        "Travel Days Must Be Greater Than Zero";

                    return View("EstimatePremium");
                }

                decimal basePremium = 1000;

                decimal premium =
                    basePremium +
                    (Days * 100);

                ViewBag.VehicleType =
                    "Travel";

                ViewBag.Destination =
                    Destination;

                ViewBag.Days =
                    Days;

                ViewBag.BasePremium =
                    basePremium;

                ViewBag.Premium =
                    premium;

                return View("EstimatePremium");
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    ex.Message;

                return View("EstimatePremium");
            }
        }

        // ================= HELPER METHODS =================

        private int GetVehicleAge(
            int ManufactureYear)
        {
            return
                DateTime.Now.Year -
                ManufactureYear;
        }

        private decimal CalculatePercentage(
            decimal amount,
            decimal percentage)
        {
            return
                (amount * percentage) / 100;
        }

        private decimal GenerateEstimate(
            decimal basePremium,
            int vehicleAge)
        {
            decimal premium =
                basePremium;

            if (vehicleAge <= 2)
            {
                premium +=
                    CalculatePercentage(
                        basePremium,
                        5);
            }
            else if (vehicleAge <= 5)
            {
                premium +=
                    CalculatePercentage(
                        basePremium,
                        10);
            }
            else
            {
                premium +=
                    CalculatePercentage(
                        basePremium,
                        15);
            }

            return premium;
        }
    }
}