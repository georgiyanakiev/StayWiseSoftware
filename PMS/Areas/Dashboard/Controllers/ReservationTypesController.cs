using PMS.Areas.Dashboard.ViewModels;
using PMS.Entities;
using PMS.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PMS.Areas.Dashboard.Controllers
{
    public class ReservationTypesController : Controller
    {
        ReservationTypesService reservationsTypesService = new ReservationTypesService();

        public ActionResult Index(string SearchTerm)
        {
            ReservationTypesListingModels model = new ReservationTypesListingModels();

            model.SearchTerm = SearchTerm;

            model.ReservationTypes = reservationsTypesService.SearchReservationTypes(SearchTerm);


            return View(model);
        }

        [HttpGet]
        public ActionResult Action(int? ID)
        {
            ReservationTypeActionModel model = new ReservationTypeActionModel();

            if (ID.HasValue)
            {
                var reservationType = reservationsTypesService.GetReservationTypeByID(ID.Value);

                model.ID = reservationType.ID;
                model.Name = reservationType.Name;
                model.Description = reservationType.Description;
            }


            return PartialView("_Action", model);
        }
        [HttpPost]
        public JsonResult Action(ReservationTypeActionModel model)
        {

            JsonResult json = new JsonResult();
            var result = false;
            if (model.ID > 0)
            {
                var reservationType = reservationsTypesService.GetReservationTypeByID(model.ID);
                reservationType.Name = model.Name;
                reservationType.Description = model.Description;

                result = reservationsTypesService.UpdateReservationType(reservationType);
            }
            else
            {
                ReservationType reservationType = new ReservationType();

                reservationType.Name = model.Name;
                reservationType.Description = model.Description;



                result = reservationsTypesService.SaveReservationType(reservationType);
            }

            if (result)
            {
                json.Data = new { Success = true };
            }
            else
            {
                json.Data = new { Success = false, Meesage = "Unable to perform action on Accommodation Types" };
            }
            return json;
        }
        [HttpGet]
        public ActionResult Delete(int ID)
        {
            ReservationTypeActionModel model = new ReservationTypeActionModel();

            var reservationType = reservationsTypesService.GetReservationTypeByID(ID);

            model.ID = reservationType.ID;


            return PartialView("_Delete", model);
        }
        [HttpPost]
        public JsonResult Delete(ReservationTypeActionModel model)
        {

            JsonResult json = new JsonResult();
            var result = false;

            var reservationType = reservationsTypesService.GetReservationTypeByID(model.ID);
            result = reservationsTypesService.DeleteReservationType(reservationType);


            if (result)
            {
                json.Data = new { Success = true };
            }
            else
            {
                json.Data = new { Success = false, Meesage = "Unable to perform action on Accommodation Types" };
            }
            return json;
        }
    }
}