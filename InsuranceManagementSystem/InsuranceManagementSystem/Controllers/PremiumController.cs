using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
namespace InsuranceManagementSystem.Controllers
{
    public class PremiumController : Controller
    {
        // ================= ESTIMATE PREMIUM =================

        public ActionResult EstimatePremium()
        {
            return View();
        }

        // ================= BIKE PREMIUM =================

        [HttpPost]
        public ActionResult CalculateBikePremium(
            string BikeModel,
            int ManufactureYear)
        {
            try
            {
                int age = GetVehicleAge(ManufactureYear);

                decimal basePremium = 2000;

                decimal premium =
                    GenerateEstimate(basePremium, age);

                ViewBag.VehicleType = "Bike";
                ViewBag.VehicleModel = BikeModel;
                ViewBag.VehicleAge = age;
                ViewBag.Premium = premium;

                return View("EstimatePremium");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View("EstimatePremium");
            }
        }

        // ================= CAR PREMIUM =================

        [HttpPost]
        public ActionResult CalculateCarPremium(
            string CarModel,
            int ManufactureYear)
        {
            try
            {
                int age = GetVehicleAge(ManufactureYear);

                decimal basePremium = 5000;

                decimal premium =
                    GenerateEstimate(basePremium, age);

                ViewBag.VehicleType = "Car";
                ViewBag.VehicleModel = CarModel;
                ViewBag.VehicleAge = age;
                ViewBag.Premium = premium;

                return View("EstimatePremium");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View("EstimatePremium");
            }
        }

        // ================= TRAVEL PREMIUM =================

        [HttpPost]
        public ActionResult CalculateTravelPremium(
            string Destination,
            int Days)
        {
            try
            {
                decimal basePremium = 1000;

                decimal premium =
                    basePremium + (Days * 100);

                ViewBag.VehicleType = "Travel";
                ViewBag.Destination = Destination;
                ViewBag.Days = Days;
                ViewBag.Premium = premium;

                return View("EstimatePremium");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View("EstimatePremium");
            }
        }

        // ================= HELPER METHODS =================

        public int GetVehicleAge(int ManufactureYear)
        {
            return DateTime.Now.Year - ManufactureYear;
        }

        public decimal CalculatePercentage(
            decimal amount,
            decimal percentage)
        {
            return (amount * percentage) / 100;
        }

        public decimal GenerateEstimate(
            decimal basePremium,
            int vehicleAge)
        {
            decimal premium = basePremium;

            if (vehicleAge <= 2)
            {
                premium += CalculatePercentage(
                    basePremium, 5);
            }
            else if (vehicleAge <= 5)
            {
                premium += CalculatePercentage(
                    basePremium, 10);
            }
            else
            {
                premium += CalculatePercentage(
                    basePremium, 15);
            }

            return premium;
        }
    }
}