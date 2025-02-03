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
    public class ReservationPackagesController : Controller
    {
        ReservationPackagesService reservationPackagesService = new ReservationPackagesService();
        ReservationTypesService reservationTypesService = new ReservationTypesService();

        DashboardService dashboardService = new DashboardService();
        public ActionResult Index(string searchTerm, int? reservationTypeID, int? page)
        {

            int recordSize = 10;
            page = page ?? 1;

            ReservationPackagesListingModels model = new ReservationPackagesListingModels();
            

            model.SearchTerm = searchTerm;
            model.ReservationTypeID = reservationTypeID;

            model.ReservationPackages = reservationPackagesService.SearchReservationPackagesCount(searchTerm, reservationTypeID, page.Value, recordSize);

            model.ReservationTypes = reservationTypesService.GetAllReservationTypes();

            var totalRecords = reservationPackagesService.SearchReservationPackagesCount(searchTerm, reservationTypeID);

            model.Pager = new Pager(totalRecords, page, recordSize);



            return View(model);
        }


        [HttpGet]
        public ActionResult Action(int? ID)
        {
            ReservationPackagesActionModel model = new ReservationPackagesActionModel();

            if (ID.HasValue) //edti record 
            {
                var reservationPackage = reservationPackagesService.GetReservationPackageByID(ID.Value);

                model.ID = reservationPackage.ID;
                model.ReservationTypeID = reservationPackage.ReservationTypeID;
                model.Name = reservationPackage.Name;
                model.NoOfRoom = reservationPackage.NoOfRoom;
                model.FeePerNight = reservationPackage.FeePerNight;
                model.ReservationPackagePictures = reservationPackagesService.GetPicturesByReservationPackageID(reservationPackage.ID);
            }

            model.ReservationTypes = reservationTypesService.GetAllReservationTypes();

            return PartialView("_Action", model);
        }
        [HttpPost]
        public JsonResult Action(ReservationPackagesActionModel model)
        {

            JsonResult json = new JsonResult();
            var result = false;

            //model.PictureIDs = "90,67,23" = ["90", "67", "23"] = {90, 67, 23}
            List<int> pictureIDs = !string.IsNullOrEmpty(model.PictureIDs) ? model.PictureIDs.Split(',').Select(x => int.Parse(x)).ToList() : new List<int>();

            var pictures = dashboardService.GetPicturesByIDs(pictureIDs);

            if (model.ID > 0) //trying to edit a record 
            {
                var reservationPackage = reservationPackagesService.GetReservationPackageByID(model.ID);

                reservationPackage.ReservationTypeID = model.ReservationTypeID;
                reservationPackage.Name = model.Name;
                reservationPackage.NoOfRoom = model.NoOfRoom;
                reservationPackage.FeePerNight = model.FeePerNight;

                reservationPackage.ReservationPackagePicture.Clear();
                reservationPackage.ReservationPackagePicture.AddRange(pictures.Select(x => new ReservationPackagePicture() { ReservationPackageID = reservationPackage.ID, PictureID = x.ID }));
                result = reservationPackagesService.UpdateReservationPackage(reservationPackage);
            }
            else // trying to create a record 
            {
                ReservationPackage reservationPackage = new ReservationPackage();

                reservationPackage.ReservationTypeID = model.ReservationTypeID;
                reservationPackage.Name = model.Name;
                reservationPackage.NoOfRoom = model.NoOfRoom;
                reservationPackage.FeePerNight = model.FeePerNight;



                reservationPackage.ReservationPackagePicture = new List<ReservationPackagePicture>();
                reservationPackage.ReservationPackagePicture.AddRange(pictures.Select(x => new ReservationPackagePicture() { PictureID = x.ID }));

                result = reservationPackagesService.SaveReservationPackage(reservationPackage);
            }

            if (result)
            {
                json.Data = new { Success = true };
            }
            else
            {
                json.Data = new { Success = false, Meesage = "Unable to perform action on Reservation Types" };
            }
            return json;
        }
        [HttpGet]
        public ActionResult Delete(int ID)
        {
            ReservationPackagesActionModel model = new ReservationPackagesActionModel();

            var reservationPackage = reservationPackagesService.GetReservationPackageByID(ID);

            model.ID = reservationPackage.ID;



            return PartialView("_Delete", model);
        }
        [HttpPost]
        public JsonResult Delete(ReservationPackagesActionModel model)
        {

            JsonResult json = new JsonResult();
            var result = false;

            var reservationPackage = reservationPackagesService.GetReservationPackageByID(model.ID);
            result = reservationPackagesService.DeleteReservationPackage(reservationPackage);


            if (result)
            {
                json.Data = new { Success = true };
            }
            else
            {
                json.Data = new { Success = false, Meesage = "Unable to perform action on Reservation Types" };
            }
            return json;
        }
    }
}