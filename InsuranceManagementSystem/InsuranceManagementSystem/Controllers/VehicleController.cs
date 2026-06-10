using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace InsuranceManagementSystem.Controllers
{
    public class VehicleController : Controller
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["InsuranceDB"].ConnectionString;

        // ================= ADD VEHICLE =================

        public ActionResult AddVehicle()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        public ActionResult AddVehicle(
            string VehicleType,
            string RegistrationNumber,
            string VehicleModel,
            string Manufacturer,
            int ManufactureYear,
            string EngineNumber,
            string ChassisNumber)
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            try
            {
                int userId =
                    Convert.ToInt32(Session["UserId"]);

                if (string.IsNullOrWhiteSpace(VehicleType))
                {
                    ViewBag.Error = "Vehicle Type Required";
                    return View();
                }

                if (string.IsNullOrWhiteSpace(RegistrationNumber))
                {
                    ViewBag.Error = "Registration Number Required";
                    return View();
                }

                if (string.IsNullOrWhiteSpace(VehicleModel))
                {
                    ViewBag.Error = "Vehicle Model Required";
                    return View();
                }

                if (string.IsNullOrWhiteSpace(Manufacturer))
                {
                    ViewBag.Error = "Manufacturer Required";
                    return View();
                }

                if (ManufactureYear <= 0 ||
                    ManufactureYear > DateTime.Now.Year)
                {
                    ViewBag.Error = "Invalid Manufacture Year";
                    return View();
                }

                if (string.IsNullOrWhiteSpace(EngineNumber))
                {
                    ViewBag.Error = "Engine Number Required";
                    return View();
                }

                if (string.IsNullOrWhiteSpace(ChassisNumber))
                {
                    ViewBag.Error = "Chassis Number Required";
                    return View();
                }

                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query = @"
                        INSERT INTO Vehicles
                        (
                            UserId,
                            VehicleType,
                            RegistrationNumber,
                            VehicleModel,
                            Manufacturer,
                            ManufactureYear,
                            EngineNumber,
                            ChassisNumber
                        )
                        VALUES
                        (
                            @UserId,
                            @VehicleType,
                            @RegistrationNumber,
                            @VehicleModel,
                            @Manufacturer,
                            @ManufactureYear,
                            @EngineNumber,
                            @ChassisNumber
                        )";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@UserId",
                        userId);

                    cmd.Parameters.AddWithValue(
                        "@VehicleType",
                        VehicleType);

                    cmd.Parameters.AddWithValue(
                        "@RegistrationNumber",
                        RegistrationNumber);

                    cmd.Parameters.AddWithValue(
                        "@VehicleModel",
                        VehicleModel);

                    cmd.Parameters.AddWithValue(
                        "@Manufacturer",
                        Manufacturer);

                    cmd.Parameters.AddWithValue(
                        "@ManufactureYear",
                        ManufactureYear);

                    cmd.Parameters.AddWithValue(
                        "@EngineNumber",
                        EngineNumber);

                    cmd.Parameters.AddWithValue(
                        "@ChassisNumber",
                        ChassisNumber);

                    con.Open();

                    cmd.ExecuteNonQuery();
                }

                TempData["Success"] =
                    "Vehicle Added Successfully";

                return RedirectToAction(
                    "MyPolicies",
                    "User");
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    ex.Message;
            }

            return View();
        }

        // ================= VEHICLE DETAILS =================

        public ActionResult VehicleDetails(int id)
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
                    string query =
                        @"SELECT *
                          FROM Vehicles
                          WHERE VehicleId=@VehicleId";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@VehicleId",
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

        // ================= EDIT VEHICLE =================

        public ActionResult EditVehicle(int id)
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
                    string query =
                        @"SELECT *
                          FROM Vehicles
                          WHERE VehicleId=@VehicleId";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@VehicleId",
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

        [HttpPost]
        public ActionResult EditVehicle(
            int VehicleId,
            string VehicleType,
            string RegistrationNumber,
            string VehicleModel,
            string Manufacturer,
            int ManufactureYear,
            string EngineNumber,
            string ChassisNumber)
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query = @"
                        UPDATE Vehicles
                        SET VehicleType=@VehicleType,
                            RegistrationNumber=@RegistrationNumber,
                            VehicleModel=@VehicleModel,
                            Manufacturer=@Manufacturer,
                            ManufactureYear=@ManufactureYear,
                            EngineNumber=@EngineNumber,
                            ChassisNumber=@ChassisNumber
                        WHERE VehicleId=@VehicleId";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@VehicleId",
                        VehicleId);

                    cmd.Parameters.AddWithValue(
                        "@VehicleType",
                        VehicleType);

                    cmd.Parameters.AddWithValue(
                        "@RegistrationNumber",
                        RegistrationNumber);

                    cmd.Parameters.AddWithValue(
                        "@VehicleModel",
                        VehicleModel);

                    cmd.Parameters.AddWithValue(
                        "@Manufacturer",
                        Manufacturer);

                    cmd.Parameters.AddWithValue(
                        "@ManufactureYear",
                        ManufactureYear);

                    cmd.Parameters.AddWithValue(
                        "@EngineNumber",
                        EngineNumber);

                    cmd.Parameters.AddWithValue(
                        "@ChassisNumber",
                        ChassisNumber);

                    con.Open();

                    cmd.ExecuteNonQuery();
                }

                TempData["Success"] =
                    "Vehicle Updated Successfully";

                return RedirectToAction(
                    "VehicleDetails",
                    new { id = VehicleId });
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    ex.Message;
            }

            return View();
        }

        // ================= DELETE VEHICLE =================

        public ActionResult DeleteVehicle(int id)
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query =
                        @"DELETE FROM Vehicles
                          WHERE VehicleId=@VehicleId";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@VehicleId",
                        id);

                    con.Open();

                    cmd.ExecuteNonQuery();
                }

                TempData["Success"] =
                    "Vehicle Deleted Successfully";

                return RedirectToAction(
                    "Dashboard",
                    "User");
            }
            catch (Exception ex)
            {
                ViewBag.Error =
                    ex.Message;
            }

            return View();
        }

        // ================= REMOTE VALIDATION =================

        public JsonResult CheckRegistrationNumber(
            string RegistrationNumber)
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query =
                        @"SELECT COUNT(*)
                          FROM Vehicles
                          WHERE RegistrationNumber=@RegistrationNumber";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@RegistrationNumber",
                        RegistrationNumber);

                    con.Open();

                    int count =
                        Convert.ToInt32(
                            cmd.ExecuteScalar());

                    return Json(
                        count == 0,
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

        public JsonResult CheckEngineNumber(
            string EngineNumber)
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query =
                        @"SELECT COUNT(*)
                          FROM Vehicles
                          WHERE EngineNumber=@EngineNumber";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@EngineNumber",
                        EngineNumber);

                    con.Open();

                    int count =
                        Convert.ToInt32(
                            cmd.ExecuteScalar());

                    return Json(
                        count == 0,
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

        public JsonResult CheckChassisNumber(
            string ChassisNumber)
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    string query =
                        @"SELECT COUNT(*)
                          FROM Vehicles
                          WHERE ChassisNumber=@ChassisNumber";

                    SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@ChassisNumber",
                        ChassisNumber);

                    con.Open();

                    int count =
                        Convert.ToInt32(
                            cmd.ExecuteScalar());

                    return Json(
                        count == 0,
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
    }
}