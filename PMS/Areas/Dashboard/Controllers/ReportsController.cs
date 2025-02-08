using System;
using PMS.Data;
using System.Web;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;
using System.Collections.Generic;
using PMS.Areas.Dashboard.ViewModels;

namespace PMS.Areas.Dashboard.Controllers
{
    public class ReportsController : Controller
    {
        // GET: Dashboard/Reports
        public ActionResult Index()
        {
            using (var context = new PMSContext())
            {
                var today = DateTime.Today;

                // Total number of rooms
                var totalRooms = context.Accommodations.Count();

                // Count of occupied rooms
                var occupiedRooms = context.Reservations
                    .Where(r => DbFunctions.TruncateTime(r.CheckInDate) <= today &&
                                DbFunctions.TruncateTime(r.CheckOutDate) >= today)
                    .Select(r => r.Accommodation) // Select the Accommodation
                    .Distinct()
                    .Count(); // Count distinct booked rooms

                // Count of dirty rooms (Assuming you have a property for room status)
                var dirtyRooms = context.Reservations.Count(r => r.ReservationStatus == "Dirty");

                // Count of no show reservations
                var noShowReservations = context.Reservations
                    .Count(r => DbFunctions.TruncateTime(r.CheckInDate) == today && r.ReservationStatus == "Confirmed");

                var model = new ReportsViewModels
                {
                    TodayCheckIns = context.Reservations.Count(r => DbFunctions.TruncateTime(r.CheckInDate) == today),
                    TodayCheckOuts = context.Reservations.Count(r => DbFunctions.TruncateTime(r.CheckOutDate) == today),
                    Adults = context.Reservations.Sum(r => r.Adults),
                    Children = context.Reservations.Sum(r => r.Children),
                    OccupiedRooms = occupiedRooms,
                    AvailableRooms = totalRooms - occupiedRooms,
                    DirtyRooms = dirtyRooms,
                    NoShowReservations = noShowReservations,
                };

                return View(model); // Pass the model to the view
            }
        }

        [HttpGet]
        public JsonResult GetTodayReports()
        {
            using (var context = new PMSContext())
            {
                var today = DateTime.Today;

                // Total number of rooms
                var totalRooms = context.Accommodations.Count();

                // Count of occupied rooms
                var occupiedRooms = context.Reservations
                    .Where(r => DbFunctions.TruncateTime(r.CheckInDate) <= today &&
                                DbFunctions.TruncateTime(r.CheckOutDate) >= today)
                    .Select(r => r.Accommodation) // Select the Accommodation
                    .Distinct()
                    .Count(); // Count distinct booked rooms

                // Count of dirty rooms
                var dirtyRooms = context.Reservations.Count(r => r.ReservationStatus == "Dirty");

                // Count of no show reservations
                var noShowReservations = context.Reservations
                    .Count(r => DbFunctions.TruncateTime(r.CheckInDate) == today && r.ReservationStatus == "Dirty");

                var reports = new
                {
                    TodayCheckIns = context.Reservations.Count(r => DbFunctions.TruncateTime(r.CheckInDate) == today),
                    TodayCheckOuts = context.Reservations.Count(r => DbFunctions.TruncateTime(r.CheckOutDate) == today),
                    OccupiedRooms = occupiedRooms,
                    AvailableRooms = totalRooms - occupiedRooms,
                    DirtyRooms = dirtyRooms,
                    NoShowReservations = noShowReservations
                };

                return Json(reports, JsonRequestBehavior.AllowGet);
            }
        }
    }
}