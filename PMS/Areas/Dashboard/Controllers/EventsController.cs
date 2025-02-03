using System;
using PMS.Data;
using System.Web;
using System.Linq;
using PMS.Entities;
using PMS.Services;
using PMS.ViewModels;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.Extensions.Logging;
using System.Net.NetworkInformation;
using PMS.Areas.Dashboard.ViewModels;
using Microsoft.Exchange.WebServices.Data;

namespace PMS.Areas.Dashboard.Controllers
{
    public class EventsController : Controller
    {

        EventsService eventsService = new EventsService();

        public EventsService GetEventsService()
        {
            return eventsService;
        }

        public ActionResult Index(string searchTerm, int? eventId, int? page, EventsService eventsService)
        {
            int recordSize = 10;
            page = page ?? 1;

            EventsViewModel model = new EventsViewModel();
          
            model.SearchTerm = searchTerm;

            model.Events = eventsService.SearchEvents(searchTerm, eventId, page.Value, recordSize);
            var totalRecords = eventsService.SearchEventsCount(searchTerm, eventId);

            model.Pager = new Pager(totalRecords, page, recordSize);

            return View(model);
        }

        public ActionResult Action(int? ID)
        {
            var model = new EventsActionModel();

            if (ID.HasValue)
            {
                var events = eventsService.GetEventsByID(ID.Value);

                if (events == null)
                {
                    return HttpNotFound("Event not found.");
                }

                model = new EventsActionModel
                {
                    // ID = events.ID,
                    EventName = events.EventName,
                    EventNumber = events.EventNumber,
                    Type = events.Type,
                    Booker = events.Booker,
                    From = events.From,
                    To = events.To,
                    Company = events.Company,
                    Atendees = events.Atendees,
                    Status = events.Status,
                    Packages = events.Packages,
                    HouseAccount = events.HouseAccount,
                    HAStatus = events.HAStatus,                 
    };
            }

            return PartialView("_Action", model);
        }

        [HttpPost]
        public JsonResult Action(EventsActionModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { Success = false, Message = "Invalid data." });
            }

            try
            {
                var result = false;

                if (model.ID > 0)
                {
                    var events = eventsService.GetEventsByID(model.ID);
                    if (events == null) throw new Exception("Event not found.");

                    events.EventName = model.EventName;
                    events.EventNumber = model.EventNumber;
                    events.Type = model.Type;
                    events.Booker = model.Booker;
                    events.From = model.From;
                    events.To = model.To;
                    events.Company = model.Company;
                    events.Atendees = model.Atendees;
                    events.Status = model.Status;
                    events.Packages = model.Packages;
                    events.HouseAccount = model.HouseAccount;
                    events.HAStatus = model.HAStatus;               
                    result = eventsService.UpdateEvents(events);
                }
                else
                {
                    var events = new Event
                    {
                        EventName = model.EventName,
                        EventNumber = model.EventNumber,
                        Type = model.Type,
                        Booker = model.Booker,
                        From = model.From,
                        To = model.To,
                        Company = model.Company,
                        Atendees = model.Atendees,
                        Status = model.Status,
                        Packages = model.Packages,
                        HouseAccount = model.HouseAccount,
                        HAStatus = model.HAStatus,
                    };

                    result = eventsService.SaveEvents(events);
                }

                return Json(new { Success = result });
            }
            catch (Exception ex)
            {
                // Log the error
                Console.WriteLine($"Error in Action method: {ex.Message}");
                return Json(new { Success = false, Message = "An error occurred while saving housekeeping details." });
            }
        }

        [HttpGet]
        public ActionResult Delete(int ID)
        {
            var events = eventsService.GetEventsByID(ID);
            if (events == null)
            {
                return HttpNotFound("Event not found.");
            }

            var model = new EventsActionModel { ID = events.ID };
            return PartialView("_Delete", model);
        }

        [HttpPost]
        public JsonResult Delete(EventsActionModel model)
        {
            if (model.ID <= 0)
            {
                return Json(new { Success = false, Message = "Invalid ID provided." });
            }

            try
            {
                var events = eventsService.GetEventsByID(model.ID);
                if (events == null) throw new Exception("Event not found.");

                var result = eventsService.DeleteEvents(events);
                return Json(new { Success = result });
            }
            catch (Exception ex)
            {
                // Log the error
                Console.WriteLine($"Error in Delete method: {ex.Message}");
                return Json(new { Success = false, Message = "An error occurred while deleting event." });
            }
        }

        [HttpPost]
        public JsonResult CompleteEvent(int id)
        {
            try
            {
                using (var context = new PMSContext())
                {
                    var eventToComplete = context.Events.FirstOrDefault(e => e.ID == id);
                    if (eventToComplete == null)
                    {
                        return Json(new { success = false, message = "Event not found." });
                    }

                    eventToComplete.Status = "Completed";
                    eventToComplete.To = DateTime.UtcNow;

                    context.SaveChanges();

                    return Json(new { success = true, message = "Event completed successfully." });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while completing the event: {ex.Message}");
                return Json(new { success = false, message = "An error occurred while completing the event." });
            }
        }


        public ActionResult PrintInvoice(int? id)
        {
            using (var context = new PMSContext())
            {
                var events = context.Events
                .FirstOrDefault(r => r.ID == id);

                if (events == null)
                {
                    return HttpNotFound("Events not found.");
                }

                return View(events);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            HttpContext.GetOwinContext().Authentication.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            return RedirectToAction("Index", "Home", new { area = "" });
        }
    }
}
