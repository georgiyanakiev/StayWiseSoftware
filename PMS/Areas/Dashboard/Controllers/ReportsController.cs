using System;
using PMS.Data;
using System.Web;
using System.Linq;
using PMS.Entities;
using PMS.ViewModels;
using System.Web.Mvc;
using System.Data.Entity;
using Microsoft.AspNetCore.Mvc;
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
                var oneWeekAgo = DateTime.Now.AddDays(-7);
                var oneMonthAgo = DateTime.Now.AddMonths(-1);
                var oneYearAgo = DateTime.Now.AddYears(-1);

                var weeklyRevenue = context.Reservations
                    .Where(r => r.CheckInDate >= oneWeekAgo)
                    .Sum(r => (decimal?)r.TotalAmount) ?? 0;

                var monthlyRevenue = context.Reservations
                    .Where(r => r.CheckInDate >= oneMonthAgo)
                    .Sum(r => (decimal?)r.TotalAmount) ?? 0;

                var annualRevenue = context.Reservations
                    .Where(r => r.CheckInDate >= oneYearAgo)
                    .Sum(r => (decimal?)r.TotalAmount) ?? 0;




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

                // Retrieve tasks for the notice board
                var tasks = context.Tasks.ToList(); // Adjust the query as needed

                // Retrieve tasks for the notice board
                var housekeepings = context.Housekeepings.ToList(); // Adjust the query as needed
                var model = new ReportsViewModels
                {
                    TodayCheckIns = context.Reservations.Count(r => DbFunctions.TruncateTime(r.CheckInDate) == today),
                    TodayCheckOuts = context.Reservations.Count(r => DbFunctions.TruncateTime(r.CheckOutDate) == today),
                    Adults = context.Reservations.Sum(r => r.Adults),
                    Children = context.Reservations.Sum(r => r.Children),
                    OccupiedRooms = occupiedRooms,
                    AvailableRooms = totalRooms - occupiedRooms,            
                    NoShowReservations = noShowReservations,
                    DirtyRooms = dirtyRooms,
                    Tasks = tasks,
                    Housekeepings = housekeepings,

                    WeeklyRevenue = weeklyRevenue,
                    MonthlyRevenue = monthlyRevenue,
                    AnnualRevenue = annualRevenue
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

                // Count of dirty rooms (Assuming you have a property for room status)
                var dirtyRooms = context.Reservations.Count(r => r.ReservationStatus == "Dirty");


                // Count of no show reservations
                var noShowReservations = context.Reservations
                    .Count(r => DbFunctions.TruncateTime(r.CheckInDate) == today && r.ReservationStatus == "Dirty");
                // Retrieve tasks for the notice board

                var tasks = context.Tasks.ToList(); // Adjust the query as needed

                // Retrieve tasks for the notice board
                var housekeepings = context.Housekeepings.ToList(); // Adjust the query as needed

                var reports = new
                {
                    TodayCheckIns = context.Reservations.Count(r => DbFunctions.TruncateTime(r.CheckInDate) == today),
                    TodayCheckOuts = context.Reservations.Count(r => DbFunctions.TruncateTime(r.CheckOutDate) == today),
                    OccupiedRooms = occupiedRooms,
                    AvailableRooms = totalRooms - occupiedRooms,                   
                    NoShowReservations = noShowReservations,
                    DirtyRooms = dirtyRooms,
                    Tasks = tasks,
                    Housekeepings = housekeepings
                };

                return Json(reports, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Reports()
        {
            var model = new ReportsViewModels
            {
                RevenueLabels = new List<string> { "Jan", "Feb", "Mar", "Apr" },
                RevenueData = new List<decimal> { 1200, 1900, 3000, 2500 },

                BookingChannelLabels = new List<string> { "Website", "OTA", "Phone", "Walk-In" },
                BookingChannelData = new List<int> { 45, 30, 15, 10 },

                DemographicLabels = new List<string> { "18-30", "31-50", "51+" },
                DemographicData = new List<int> { 35, 45, 20 }
            };

            return View(model);
        }
    }
}