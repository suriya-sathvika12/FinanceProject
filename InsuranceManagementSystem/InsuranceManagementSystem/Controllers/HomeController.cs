using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace InsuranceManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        // Home Page
        public ActionResult Index()
        {
            return View();
        }

        // About Us Page
        public ActionResult About()
        {
            ViewBag.Message = "About Insurance Management System";

            return View();
        }

        // Contact Page
        public ActionResult Contact()
        {
            ViewBag.Message = "Contact Us";

            return View();
        }

        // FAQ Page
        public ActionResult FAQ()
        {
            ViewBag.Message = "Frequently Asked Questions";

            return View();
        }
    }
}