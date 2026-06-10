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
    public class VehicleController : Controller
    {
        SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["InsuranceDB"].ConnectionString);

        // ================= ADD VEHICLE =================

        public ActionResult AddVehicle()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddVehicle(
            int UserId,
            string VehicleType,
            string RegistrationNumber,
            string VehicleModel,
            string Manufacturer,
            int ManufactureYear,
            string EngineNumber,
            string ChassisNumber)
        {
            try
            {
                string query = @"INSERT INTO Vehicles
                                (UserId,VehicleType,RegistrationNumber,
                                 VehicleModel,Manufacturer,
                                 ManufactureYear,EngineNumber,
                                 ChassisNumber)
                                 VALUES
                                (@UserId,@VehicleType,@RegistrationNumber,
                                 @VehicleModel,@Manufacturer,
                                 @ManufactureYear,@EngineNumber,
                                 @ChassisNumber)";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@UserId", UserId);
                cmd.Parameters.AddWithValue("@VehicleType", VehicleType);
                cmd.Parameters.AddWithValue("@RegistrationNumber", RegistrationNumber);
                cmd.Parameters.AddWithValue("@VehicleModel", VehicleModel);
                cmd.Parameters.AddWithValue("@Manufacturer", Manufacturer);
                cmd.Parameters.AddWithValue("@ManufactureYear", ManufactureYear);
                cmd.Parameters.AddWithValue("@EngineNumber", EngineNumber);
                cmd.Parameters.AddWithValue("@ChassisNumber", ChassisNumber);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                return RedirectToAction("VehicleDetails");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View();
        }

        // ================= VEHICLE DETAILS =================

        public ActionResult VehicleDetails(int id)
        {
            DataTable dt = new DataTable();

            string query =
                "SELECT * FROM Vehicles WHERE VehicleId=@VehicleId";

            SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@VehicleId", id);

            SqlDataAdapter da =
                new SqlDataAdapter(cmd);

            da.Fill(dt);

            return View(dt);
        }

        // ================= EDIT VEHICLE =================

        public ActionResult EditVehicle(int id)
        {
            DataTable dt = new DataTable();

            string query =
                "SELECT * FROM Vehicles WHERE VehicleId=@VehicleId";

            SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@VehicleId", id);

            SqlDataAdapter da =
                new SqlDataAdapter(cmd);

            da.Fill(dt);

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
            try
            {
                string query = @"UPDATE Vehicles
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

                cmd.Parameters.AddWithValue("@VehicleId", VehicleId);
                cmd.Parameters.AddWithValue("@VehicleType", VehicleType);
                cmd.Parameters.AddWithValue("@RegistrationNumber", RegistrationNumber);
                cmd.Parameters.AddWithValue("@VehicleModel", VehicleModel);
                cmd.Parameters.AddWithValue("@Manufacturer", Manufacturer);
                cmd.Parameters.AddWithValue("@ManufactureYear", ManufactureYear);
                cmd.Parameters.AddWithValue("@EngineNumber", EngineNumber);
                cmd.Parameters.AddWithValue("@ChassisNumber", ChassisNumber);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                return RedirectToAction("VehicleDetails",
                    new { id = VehicleId });
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View();
        }

        // ================= DELETE VEHICLE =================

        public ActionResult DeleteVehicle(int id)
        {
            try
            {
                string query =
                    "DELETE FROM Vehicles WHERE VehicleId=@VehicleId";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@VehicleId", id);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View();
        }

        // ================= REMOTE VALIDATION =================

        public JsonResult CheckRegistrationNumber(
            string RegistrationNumber)
        {
            string query =
                "SELECT COUNT(*) FROM Vehicles WHERE RegistrationNumber=@RegistrationNumber";

            SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@RegistrationNumber",
                RegistrationNumber);

            con.Open();

            int count =
                (int)cmd.ExecuteScalar();

            con.Close();

            return Json(count == 0,
                JsonRequestBehavior.AllowGet);
        }

        public JsonResult CheckEngineNumber(
            string EngineNumber)
        {
            string query =
                "SELECT COUNT(*) FROM Vehicles WHERE EngineNumber=@EngineNumber";

            SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@EngineNumber",
                EngineNumber);

            con.Open();

            int count =
                (int)cmd.ExecuteScalar();

            con.Close();

            return Json(count == 0,
                JsonRequestBehavior.AllowGet);
        }

        public JsonResult CheckChassisNumber(
            string ChassisNumber)
        {
            string query =
                "SELECT COUNT(*) FROM Vehicles WHERE ChassisNumber=@ChassisNumber";

            SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@ChassisNumber",
                ChassisNumber);

            con.Open();

            int count =
                (int)cmd.ExecuteScalar();

            con.Close();

            return Json(count == 0,
                JsonRequestBehavior.AllowGet);
        }
    }
}