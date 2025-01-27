using System;
using PMS.Data;
using System.IO;
using System.Web;
using System.Linq;
using PMS.Entities;
using PMS.Services;
using System.Web.Mvc;
using System.Data.Entity;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using PMS.Areas.Dashboard.ViewModels;

namespace PMS.Areas.Dashboard.Controllers
{
    public class DashboardController : Controller
    {

        // GET: Dashboard/Reports
        public ActionResult Index()
        {

            using (var context = new PMSContext())
            {
                var today = DateTime.Today;
                var model = new ReportsViewModels
                {
                    TodayCheckIns = context.Reservations.Count(r => DbFunctions.TruncateTime(r.CheckInDate) == today),
                    TodayCheckOuts = context.Reservations.Count(r => DbFunctions.TruncateTime(r.CheckOutDate) == today),
                    Adults = context.Reservations.Sum(r => r.Adults),
                    Children = context.Reservations.Sum(r => r.Children),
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

                var reports = new
                {
                    TodayCheckIns = context.Reservations.Count(r => DbFunctions.TruncateTime(r.CheckInDate) == today),
                    TodayCheckOuts = context.Reservations.Count(r => DbFunctions.TruncateTime(r.CheckOutDate) == today)
                };

                return Json(reports, JsonRequestBehavior.AllowGet);
            }
        }
    }
}