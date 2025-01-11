using PMS.Areas.Dashboard.ViewModels;
using PMS.Entities;
using PMS.Services;
using PMS.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PMS.Controllers
{
    public class ReservationsHomeController : Controller
    {
        ReservationTypesService reservationTypesService = new ReservationTypesService();
        ReservationPackagesService reservationPackagesService = new ReservationPackagesService();
        ReservationsService reservationsService = new ReservationsService();

        public ActionResult Index(int reservationTypeID, int? reservationPackageID)
        {
            ReservationViewModels model = new ReservationViewModels();

            model.ReservationType = reservationTypesService.GetReservationTypeByID(reservationTypeID);

            model.ReservationPackages = reservationPackagesService.GetAllReservationPackagesByReservationType(reservationTypeID);

            model.SelectedReservationPackageID = reservationPackageID.HasValue ? reservationPackageID.Value : model.ReservationPackages.First().ID;

            model.Reservations = reservationsService.GetAllReservationsByReservationPackage(model.SelectedReservationPackageID);

            return View(model);
        }

        public ActionResult Details(int reservationPackageID)
        {
            ReservationPackageDetailsViewModel model = new ReservationPackageDetailsViewModel();

            model.ReservationPackage = reservationPackagesService.GetReservationPackageByID(reservationPackageID);

            return View(model);
        }

        public ActionResult CheckAvailability(CheckReservationAvailabilityViewModel model)
        {
            return View();
        }

        private class ReservationPackageDetailsViewModel
        {
            public ReservationPackage ReservationPackage { get; set; }
        }

        public class CheckReservationAvailabilityViewModel
        {
            public int CheckReservationAvailability { get; set; }
        }
    }
}