using System;
using System.Web;
using System.Linq;
using PMS.Entities;
using PMS.Services;
using PMS.ViewModels;
using System.Web.Mvc;
using System.Collections.Generic;
using PMS.Areas.Dashboard.ViewModels;

namespace PMS.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ReservationViewModels model = new ReservationViewModels();

            AccommodationTypesService service = new AccommodationTypesService();
            AccommodationPackagesService accommodationPackagesService = new AccommodationPackagesService();
       
            
            return View(model);
        }

        public ActionResult KnowMore()
        {
           
            return View();
        }

        public ActionResult ViewDetail()
        {

            return View();
        }
    }
}