using System;
using System.Web;
using System.Linq;
using PMS.Entities;
using PMS.Services;
using PMS.ViewModels;
using System.Web.Mvc;
using System.Collections.Generic;
using PMS.Areas.Dashboard.ViewModels;

namespace PMS.Areas.Dashboard.Controllers
{
    public class AccommodationsController : Controller
    {
        AccommodationPackagesService accommodationPackagesService = new AccommodationPackagesService();
        AccommodationsService accommodationsService = new AccommodationsService();
        AccommodationTypesService accommodationTypesService = new AccommodationTypesService();

        public ActionResult Index(string searchTerm, int? accommodationPackageID, int? accommodationTypeID, int? page)
        {
            int recordSize = 10;
            page = page ?? 1;

            ViewModels.AccommodationViewModels model = new ViewModels.AccommodationViewModels();

            model.SearchTerm = searchTerm;
            model.AccommodationPackageID = accommodationPackageID;
            model.AccommodationTypeID = accommodationTypeID;
            model.AccommodationPackages = accommodationPackagesService.GetAllAccommodationPackages();
            model.AccommodationTypes = accommodationTypesService.GetAllAccommodationTypes(); // added
            model.Accommodations = accommodationsService.SearchAccommodations(searchTerm, accommodationPackageID, page.Value, recordSize);
            var totalRecords = accommodationsService.SearchAccommodationsCount(searchTerm, accommodationPackageID);

            model.Pager = new Pager(totalRecords, page, recordSize);

            return View(model);
        }

        [HttpGet]
        public ActionResult Action(int? ID)
        {
            AccommodationActionModel model = new AccommodationActionModel();

            if (ID.HasValue) 
            {
                var accommodation = accommodationsService.GetAccommodationByID(ID.Value);

                model.ID = accommodation.ID;
                model.AccommodationPackageID = accommodation.AccommodationPackageID;
                model.AccommodationTypeID = (int)accommodation.AccommodationTypeID;
                model.Name = accommodation.Name;
                model.Description = accommodation.Description;
            }

            model.AccommodationPackages = accommodationPackagesService.GetAllAccommodationPackages();
            model.AccommodationTypes = accommodationTypesService.GetAllAccommodationTypes();

            return PartialView("_Action", model);
        }

        [HttpPost]
        public JsonResult Action(AccommodationActionModel model)
        {
            JsonResult json = new JsonResult();

            var result = false;

            if (model.ID > 0) 
            {
                var accommodation = accommodationsService.GetAccommodationByID(model.ID);

                accommodation.AccommodationPackageID = (int)model.AccommodationPackageID;
                accommodation.AccommodationTypeID = model.AccommodationTypeID;
                accommodation.Name = model.Name;
                accommodation.Description = model.Description;

                result = accommodationsService.UpdateAccommodation(accommodation);
            }
            else 
            {
                Accommodation accommodation = new Accommodation();

                accommodation.AccommodationPackageID = (int)model.AccommodationPackageID;
                accommodation.AccommodationTypeID = model.AccommodationTypeID;
                accommodation.Name = model.Name;
                accommodation.Description = model.Description;

                result = accommodationsService.SaveAccommodation(accommodation);
            }

            if (result)
            {
                json.Data = new { Success = true };
            }
            else
            {
                json.Data = new { Success = false, Message = "Unable to perform action on Accommodation." };
            }

            return json;
        }

        [HttpGet]
        public ActionResult Delete(int ID)
        {
            AccommodationActionModel model = new AccommodationActionModel();

            var accommodation = accommodationsService.GetAccommodationByID(ID);

            model.ID = accommodation.ID;

            return PartialView("_Delete", model);
        }

        [HttpPost]
        public JsonResult Delete(AccommodationActionModel model)
        {
            JsonResult json = new JsonResult();

            var result = false;

            var accommodation = accommodationsService.GetAccommodationByID(model.ID);

            result = accommodationsService.DeleteAccommodation(accommodation);

            if (result)
            {
                json.Data = new { Success = true };
            }
            else
            {
                json.Data = new { Success = false, Message = "Unable to perform action on Accommodation." };
            }

            return json;
        }
    }
}