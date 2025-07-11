using System;
using PMS.Data;
using System.Web;
using System.Linq;
using PMS.Entities;
using PMS.Services;
using PMS.ViewModels;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using PMS.Areas.Dashboard.ViewModels;

namespace PMS.Areas.Dashboard.Controllers
{
    public class HousekeepingController : Controller
    {

        HousekeepingService housekeepingService = new HousekeepingService();
        RoomService roomService = new RoomService();
        AccommodationTypesService accommodationTypeService = new AccommodationTypesService();
        AccommodationsService accommodationService = new AccommodationsService();

        public ActionResult Index(string searchTerm, int? roomID, int? page)
        {
            int recordSize = 10;
            page = page ?? 1;

            HousekeepingViewModels model = new HousekeepingViewModels();

            model.Rooms = roomService.GetAllRooms();
            model.SearchTerm = searchTerm;
            model.Accommodations = accommodationService.GetAllAccommodations();
            model.AccommodationTypes = accommodationTypeService.GetAllAccommodationTypes();

            model.Housekeepings = housekeepingService.SearchHousekeepingTasks(searchTerm, roomID, page.Value, recordSize);
            var totalRecords = housekeepingService.SearchHousekeepingsCount(searchTerm, roomID);

            model.Pager = new Pager(totalRecords, page, recordSize);

            return View(model);
        }

        public ActionResult Action(int? ID)
        {
            var model = new HousekeepingActionModel();

            if (ID.HasValue)
            {
                var housekeeping = housekeepingService.GetHousekeepingByID(ID.Value);

                if (housekeeping == null)
                {
                    return HttpNotFound("Housekeeping task not found.");
                }

                model = new HousekeepingActionModel
                {
                   // ID = housekeeping.ID,
                    Type = housekeeping.Type,
                    AccommodationID = (int)housekeeping.AccommodationID,
                    Building = housekeeping.Building,
                    Floor = housekeeping.Floor,
                    Section = housekeeping.Section,
                    GuestStatus = housekeeping.GuestStatus,
                    AccommodationTypeID = housekeeping.AccommodationTypeID,
                    Status = housekeeping.Status,
                    Assignee = housekeeping.Assignee,
                    Layout = housekeeping.Layout,
                    Articles = housekeeping.Articles,
                    Services = housekeeping.Services,
                    Notes = housekeeping.Notes
                };
            }
            model.AccommodationTypes = accommodationTypeService.GetAllAccommodationTypes();
            model.Accommodations = accommodationService.GetAllAccommodations();
            return PartialView("_Action", model);
        }

        [HttpPost]
        public JsonResult Action(HousekeepingActionModel model)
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
                    var housekeeping = housekeepingService.GetHousekeepingByID(model.ID);
                    if (housekeeping == null) throw new Exception("Housekeeping not found.");

                    housekeeping.Type = model.Type;
                    housekeeping.AccommodationID = model.AccommodationID;
                    housekeeping.Building = model.Building;
                    housekeeping.Floor = model.Floor;
                    housekeeping.Section = model.Section;
                    housekeeping.GuestStatus = model.GuestStatus;
                    housekeeping.AccommodationTypeID = (int)model.AccommodationTypeID;
                    housekeeping.Status = model.Status;
                    housekeeping.Assignee = model.Assignee;
                    housekeeping.Layout = model.Layout;
                    housekeeping.Articles = model.Articles;
                    housekeeping.Services = model.Services;
                    housekeeping.Notes = model.Notes;

                    result = housekeepingService.UpdateHousekeeping(housekeeping);
                }
                else
                {
                    var housekeeping = new Housekeeping
                    {
                        Type = model.Type,
                        AccommodationID = model.AccommodationID,
                        Building = model.Building,
                        Floor = model.Floor,
                        Section = model.Section,
                        GuestStatus = model.GuestStatus,
                        AccommodationTypeID = (int)model.AccommodationTypeID,
                        Status = model.Status,
                        Assignee = model.Assignee,
                        Layout = model.Layout,
                        Articles = model.Articles,
                        Services = model.Services,
                        Notes = model.Notes
                    };

                    result = housekeepingService.SaveHousekeeping(housekeeping);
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
            var housekeeping = housekeepingService.GetHousekeepingByID(ID);
            if (housekeeping == null)
            {
                return HttpNotFound("Housekeeping task not found.");
            }

            var model = new HousekeepingActionModel { ID = housekeeping.ID };
            return PartialView("_Delete", model);
        }

        [HttpPost]
        public JsonResult Delete(HousekeepingActionModel model)
        {
            if (model.ID <= 0)
            {
                return Json(new { Success = false, Message = "Invalid ID provided." });
            }

            try
            {
                var housekeeping = housekeepingService.GetHousekeepingByID(model.ID);
                if (housekeeping == null) throw new Exception("Housekeeping not found.");

                var result = housekeepingService.DeleteHousekeeping(housekeeping);
                return Json(new { Success = result });
            }
            catch (Exception ex)
            {
                // Log the error
                Console.WriteLine($"Error in Delete method: {ex.Message}");
                return Json(new { Success = false, Message = "An error occurred while deleting housekeeping." });
            }
        }

        public ActionResult CheckOut(int id)
        {
            using (var context = new PMSContext())
            {
                var housekeeping = context.Housekeepings.FirstOrDefault(r => r.ID == id);
                if (housekeeping == null)
                {
                    return HttpNotFound("Housekeeping task not found.");
                }

                housekeeping.Status = "Completed";
                housekeeping.GuestStatus = "Completed";

                context.SaveChanges();

                TempData["SuccessMessage"] = $"{housekeeping.Type} has been completed successfully.";
                return RedirectToAction("Index");
            }         
        }

        public ActionResult PrintInvoice(int id)
        {
            using (var context = new PMSContext())
            {
                var housekeeping = context.Housekeepings               
                .FirstOrDefault(r => r.ID == id);

                if (housekeeping == null)
                {
                    return HttpNotFound("Housekeeping task not found.");
                }

                return View(housekeeping);
            }
        }

        [HttpPost]
        public JsonResult UpdateRoomStatus(UpdateRoomStatusModel model)
        {
            if (model == null || model.HousekeepingId <= 0 || string.IsNullOrEmpty(model.RoomStatus))
            {
                return Json(new { success = false, message = "Invalid data received." });
            }

            try
            {
                using (var db = new PMSContext()) // Ensure you use your DbContext
                {
                    var housekeeping = db.Housekeepings.Find(model.HousekeepingId);
                    if (housekeeping == null)
                    {
                        return Json(new { success = false, message = "Housekeeping entry not found." });
                    }

                    // ✅ Convert the received string to an Enum
                    if (Enum.TryParse(model.RoomStatus, true, out RoomStatus parsedStatus))
                    {
                        housekeeping.RoomStatus = parsedStatus;  // ✅ Ensure property exists in entity
                        db.SaveChanges();
                        return Json(new { success = true });
                    }
                    else
                    {
                        return Json(new { success = false, message = "Invalid room status value." });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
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
