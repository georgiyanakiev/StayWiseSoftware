using PMS.Areas.Dashboard.ViewModels.ReservationsViewModels;
using PMS.Entities;
using PMS.Services;
using PMS.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static PMS.ViewModels.ReservationsViewModels;

namespace PMS.Controllers
{
    public class ReservationsController : Controller
    {
        ReservationTypesService reservationTypesService = new ReservationTypesService();
        ReservationPackagesService reservationPackagesService = new ReservationPackagesService();
        ReservationsService reservationsService = new ReservationsService();

        public ActionResult Index(int reservationTypeID, int? reservationPackageID)
        {
            var model = new ReservationsViewModels
            {
                ReservationType = (IEnumerable<ReservationType>)reservationTypesService.GetReservationTypeByID(reservationTypeID),
                ReservationPackages = reservationPackagesService.GetAllReservationPackagesByReservationType(reservationTypeID).ToList()
            };

            if (model.ReservationPackages == null || !model.ReservationPackages.Any())
            {
                return RedirectToAction("ErrorPage"); // Handle empty packages case
            }

            if (model.ReservationPackages.Any())
            {
                model.SelectedReservationPackageID = reservationPackageID ?? model.ReservationPackages.First().ReservationPackageID;
            }
            else
            {
                // Handle the case when there are no reservation packages
                return RedirectToAction("ErrorPage"); // Or another appropriate action
            }
            // Set SelectedReservationPackageID safely
            model.SelectedReservationPackageID = reservationPackageID ?? model.ReservationPackages.First().ReservationPackageID;

            // Fetch reservations based on the selected package, with safe handling
            model.Reservations = reservationsService
                                 .GetAllReservationsByReservationPackage(model.SelectedReservationPackageID)
                                 ?.ToList() ?? new List<Reservation>();
            return View(model);
        }

        public ActionResult Details(int reservationPackageID)
        {
            ReservationPackageDetailsViewModel model = new ReservationPackageDetailsViewModel();

            model.ReservationPackage = reservationPackagesService.GetReservationPackageByID(reservationPackageID);

            return View(model);
        }

        public ActionResult CheckAvailability(int checkAvailabilityID)
        {
            CheckReservationAvailabilityViewModel model = new CheckReservationAvailabilityViewModel();

            model.ReservationsService = reservationsService.GetReservationByID(checkAvailabilityID);
   
            return View();
        }
    }
}